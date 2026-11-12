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

using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using System.Security.Claims;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Domain.Models.Staging;
using PAP.Web.Models.Profiles;
using PAP.Web.Services.BackgroundServices;
using PAP.Web.Shared.Claims;
using PAP.Web.Shared.Person;
using PAP.Web.Shared.Projects;
using PAPIntegration.Contracts;
using PAPIntegration.Serialization;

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
            pap.DisableTenantFilter = true; // logic test without tenant context
            var consumer = new StagingProposalConsumer(
                staging, pap, null!, null!, scopes.Object, null!, null!,
                Options.Create(new StagingConsumerOptions()),
                NullLogger<StagingProposalConsumer>.Instance, null!, Authorization(true));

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
            pap.DisableTenantFilter = true; // logic test without tenant context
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
                staging, pap, null!, null!, scopes.Object, null!, null!,
                Options.Create(new StagingConsumerOptions()),
                NullLogger<StagingProposalConsumer>.Instance, accessor.Object, Authorization(true));

            Assert.Equal(1, await consumer.ProcessBatchAsync(CancellationToken.None));
            Assert.Single(await pap.Projects.ToListAsync());
            var proposal = await staging.StagingProposals.SingleAsync();
            Assert.Equal(IntegrationInboxStatus.Processed, proposal.Status);
            Assert.Equal(42, proposal.PapProjectId);
            Assert.Equal(1, proposal.Attempts);
            Assert.NotNull(proposal.ProcessedAtUtc);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task NewProposal_SavesDraftPublicIdBeforeProjectReview(bool interfacePermissions)
        {
            await using var stagingConnection = new SqliteConnection("Data Source=:memory:");
            await stagingConnection.OpenAsync();
            await using var staging = new SqliteStagingContext(
                new DbContextOptionsBuilder<StagingContext>().UseSqlite(stagingConnection).Options);
            await staging.Database.EnsureCreatedAsync();

            await using var papConnection = new SqliteConnection("Data Source=:memory:");
            await papConnection.OpenAsync();
            await using var pap = new PAPContext(new DbContextOptionsBuilder<PAPContext>()
                .UseSqlite(papConnection).Options, null!);
            pap.DisableTenantFilter = true; // logic test without tenant context
            await pap.Database.EnsureCreatedAsync();

            var person = new Person("importer", "importer@example.org")
            {
                FirstName = "Import",
                LastName = "Service"
            };
            pap.Persons.Add(person);
            await pap.SaveChangesAsync();

            var tenantId = Guid.NewGuid();
            pap.Projects.Add(new Project
            {
                Tenant = tenantId.ToString(), Name = "Existing", PublicID = "existing-1",
                PetName = "foo-bar-2026", Requester = person, Status = ProjectStatus.Review
            });
            await pap.SaveChangesAsync();
            var proposal = new StagingProposal
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                SourceSystem = "FDPG",
                ExternalRequestId = "proposal-new",
                PayloadType = nameof(ProposalImportPayload),
                PayloadJson = IntegrationJsonSerializer.Serialize(new ProposalImportPayload
                {
                    TenantId = tenantId,
                    SourceSystem = "FDPG",
                    ExternalRequestId = "proposal-new",
                    RawProposalId = "proposal-new",
                    Project = new ProjectImportPayload
                    {
                        Name = "Imported project",
                        Petname = "Foo Bar_2026",
                        Financiation = [],
                        ProjectKind = []
                    },
                    DataRequest = new DataRequestImportPayload
                    {
                        CtoNo = "pending",
                        DataDescription = "Requested data"
                    }
                }),
                ReceivedAtUtc = DateTimeOffset.UtcNow
            };
            foreach (var (name, category) in new[]
            {
                ("antrag.pdf", StagingFileCategory.ProposalPdf),
                ("query.json", StagingFileCategory.FeasibilityQuery),
                ("daten.xlsx", StagingFileCategory.GeneralAppendix),
                ("anhang.pdf", StagingFileCategory.GeneralAppendix),
            })
            {
                proposal.Files.Add(new StagingProposalFile
                {
                    Id = Guid.NewGuid(), ExternalFileId = name, FileName = name, FileCategory = category,
                    ContentType = "application/octet-stream", Content = [1], FileSize = 1, ChecksumHex = "00",
                    CreatedAtUtc = DateTimeOffset.UtcNow
                });
            }
            staging.StagingProposals.Add(proposal);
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
            var personResolver = new Mock<IPersonResolver>();
            personResolver.Setup(x => x.GetCurrentPersonAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(person);
            var mapper = new MapperConfiguration(
                cfg => cfg.AddProfile<StagingImportProfile>(),
                NullLoggerFactory.Instance).CreateMapper();
            var consumer = new StagingProposalConsumer(
                staging, pap, null!, new ProjectManager(new ProjectStore(pap)), scopes.Object,
                personResolver.Object, mapper, Options.Create(new StagingConsumerOptions()),
                NullLogger<StagingProposalConsumer>.Instance, accessor.Object, Authorization(interfacePermissions));

            Assert.Equal(1, await consumer.ProcessBatchAsync(CancellationToken.None));
            if (!interfacePermissions)
            {
                // without Integration.Create in the tenant nothing is imported (P1-3a)
                Assert.DoesNotContain(await pap.Projects.ToListAsync(), x => x.Name == "Imported project");
                Assert.Equal(IntegrationInboxStatus.Failed, proposal.Status);
                Assert.Contains(PAP.Web.Shared.Authorization.PAPPermissions.Integration.Create, proposal.LastError);
                return;
            }

            // The review transition has no machine in this test. The project must already
            // have been saved with a non-null draft ID when that step is reached.
            var savedProject = await pap.Projects.SingleAsync(x => x.Name == "Imported project");
            Assert.False(string.IsNullOrWhiteSpace(savedProject.PublicID));
            Assert.Equal("foo-bar-2026-2", savedProject.PetName);
            Assert.Equal(savedProject.ID, proposal.PapProjectId);
            Assert.Equal(IntegrationInboxStatus.Failed, proposal.Status);

            // proposal PDF, feasibility query and data set description get their own file type
            var fileTypes = await pap.Files.Where(f => f.Project.ID == savedProject.ID).ToDictionaryAsync(f => f.FileName, f => f.FileType);
            Assert.Equal(FileType.ProposalPdf, fileTypes["antrag.pdf"]);
            Assert.Equal(FileType.FeasibilityQuery, fileTypes["query.json"]);
            Assert.Equal(FileType.DataRequestDescription, fileTypes["daten.xlsx"]);
            Assert.Equal(FileType.ProjectDescription, fileTypes["anhang.pdf"]);
            Assert.DoesNotContain("PublicID", proposal.LastError ?? string.Empty);
        }

        private static IAuthorizationService Authorization(bool allow)
        {
            var authorization = new Mock<IAuthorizationService>();
            authorization.Setup(x => x.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object?>(), It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
                .ReturnsAsync(allow ? AuthorizationResult.Success() : AuthorizationResult.Failed());
            return authorization.Object;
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
