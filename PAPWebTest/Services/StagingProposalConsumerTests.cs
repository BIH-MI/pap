// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using System.Security.Claims;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Domain.Models.Staging;
using PAP.Web.Services.BackgroundServices;
using PAP.Web.Shared.Claims;

namespace PAP.Web.Test.Services
{
    public class StagingProposalConsumerTests
    {
        [Fact]
        public void StagingMigration_AddsPapProjectIdWithoutModelDrift()
        {
            using var context = new StagingContext(new DbContextOptionsBuilder<StagingContext>()
                .UseNpgsql("Host=localhost;Database=unused;Username=unused").Options);

            var script = context.GetService<IMigrator>().GenerateScript();
            Assert.Contains("ADD \"PapProjectId\" integer", script);
            Assert.False(context.Database.HasPendingModelChanges());
        }

        [Fact]
        public async Task FailedProposal_IsRetriedOnlyAfterManualReset_AndCountsEachAttempt()
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<StagingContext>().UseSqlite(connection).Options;
            await using var staging = new SqliteStagingContext(options);
            await staging.Database.EnsureCreatedAsync();

            var proposal = new StagingProposal
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                SourceSystem = "FDPG",
                ExternalRequestId = "proposal-1",
                PayloadType = "ProposalImportPayload",
                PayloadJson = "{}",
                ReceivedAtUtc = DateTimeOffset.UtcNow
            };
            staging.StagingProposals.Add(proposal);
            await staging.SaveChangesAsync();

            var scopes = new Mock<IServicePrincipalExecutionScopeFactory>();
            scopes.Setup(x => x.CreateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("No service principal"));

            var papOptions = new DbContextOptionsBuilder<PAPContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
            await using var pap = new PAPContext(papOptions, null!);
            var consumer = new StagingProposalConsumer(
                staging, pap, null!, scopes.Object, null!, null!,
                Options.Create(new StagingConsumerOptions()),
                NullLogger<StagingProposalConsumer>.Instance, null!);

            Assert.Equal(1, await consumer.ProcessBatchAsync(CancellationToken.None));
            await staging.Entry(proposal).ReloadAsync();
            Assert.Equal(IntegrationInboxStatus.Failed, proposal.Status);
            Assert.Equal(1, proposal.Attempts);
            Assert.NotNull(proposal.ProcessingStartedAtUtc);
            Assert.Equal("No service principal", proposal.LastError);

            var firstStart = proposal.ProcessingStartedAtUtc;
            Assert.Equal(0, await consumer.ProcessBatchAsync(CancellationToken.None));
            await staging.Entry(proposal).ReloadAsync();
            Assert.Equal(1, proposal.Attempts);

            proposal.Status = IntegrationInboxStatus.New;
            await staging.SaveChangesAsync();

            Assert.Equal(1, await consumer.ProcessBatchAsync(CancellationToken.None));
            await staging.Entry(proposal).ReloadAsync();
            Assert.Equal(IntegrationInboxStatus.Failed, proposal.Status);
            Assert.Equal(2, proposal.Attempts);
            Assert.True(proposal.ProcessingStartedAtUtc >= firstStart);
        }

        [Fact]
        public async Task ExistingPapProject_IsNotImportedAgain()
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            await using var staging = new SqliteStagingContext(
                new DbContextOptionsBuilder<StagingContext>().UseSqlite(connection).Options);
            await staging.Database.EnsureCreatedAsync();

            var tenantId = Guid.NewGuid();
            await using var pap = new PAPContext(new DbContextOptionsBuilder<PAPContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options, null!);
            pap.Projects.Add(new Project
            {
                ID = 42,
                PublicID = "project-42",
                Name = "Imported project",
                Tenant = tenantId.ToString(),
                Status = ProjectStatus.Review,
                Requester = new Person("importer", "importer@example.org")
                {
                    FirstName = "Import",
                    LastName = "Service"
                }
            });
            await pap.SaveChangesAsync();

            staging.StagingProposals.Add(new StagingProposal
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                SourceSystem = "FDPG",
                ExternalRequestId = "proposal-42",
                PapProjectId = 42,
                PayloadType = "ProposalImportPayload",
                PayloadJson = "{}",
                ReceivedAtUtc = DateTimeOffset.UtcNow
            });
            await staging.SaveChangesAsync();

            var scopes = new Mock<IServicePrincipalExecutionScopeFactory>();
            scopes.Setup(x => x.CreateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ServicePrincipalExecutionContext
                {
                    Principal = new ClaimsPrincipal(),
                    TenantId = tenantId.ToString()
                });
            var accessor = new Mock<IBackgroundExecutionContextAccessor>();
            accessor.Setup(x => x.BeginScope(It.IsAny<ClaimsPrincipal>(), It.IsAny<string>()))
                .Returns(new Mock<IDisposable>().Object);
            var consumer = new StagingProposalConsumer(
                staging, pap, null!, scopes.Object, null!, null!,
                Options.Create(new StagingConsumerOptions()),
                NullLogger<StagingProposalConsumer>.Instance, accessor.Object);

            Assert.Equal(1, await consumer.ProcessBatchAsync(CancellationToken.None));
            Assert.Single(await pap.Projects.ToListAsync());
            var proposal = await staging.StagingProposals.SingleAsync();
            Assert.Equal(IntegrationInboxStatus.Processed, proposal.Status);
            Assert.Equal(42, proposal.PapProjectId);
            Assert.Equal(1, proposal.Attempts);
            Assert.NotNull(proposal.ProcessedAtUtc);
        }

        // SQLite cannot order DateTimeOffset directly; PostgreSQL supports this in production.
        private sealed class SqliteStagingContext(DbContextOptions<StagingContext> options) : StagingContext(options)
        {
            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);
                modelBuilder.Entity<StagingProposal>()
                    .Property(x => x.ReceivedAtUtc)
                    .HasConversion(x => x.UtcDateTime, x => new DateTimeOffset(x, TimeSpan.Zero));
            }
        }
    }
}
