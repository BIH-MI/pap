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

using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Domain.Models.Staging;
using PAPIntegration.Contracts;
using PAPIntegration.Serialization;
using PAP.Web.Data;
using PAP.Web.Services.BackgroundServices;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Role;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// S1b (B-06): permissions of a service principal are bound to the tenant of its role assignment,
    /// and the staging import runs end-to-end with the real service principal scope.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ServicePrincipalTests(IntegrationFixture fixture)
    {
        private const string ClientId = "fdpg-import";
        private static readonly SemaphoreSlim SetupLock = new(1, 1);

        private Personas P => fixture.Personas;

        [Fact]
        public async Task ServicePrincipalPermission_IsBoundToItsTenant()
        {
            await EnsureServicePrincipalAsync();
            using var scope = fixture.Factory.Services.CreateScope();
            var executionScopes = scope.ServiceProvider.GetRequiredService<IServicePrincipalExecutionScopeFactory>();
            var authorization = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();

            var context = await executionScopes.CreateAsync(ClientId, P.TenantA);

            Assert.True(await authorization.AuthorizePermissionInTenantAsync(context.Principal, P.TenantA, PAPPermissions.Integration.Create));
            Assert.True(await authorization.AuthorizePermissionInTenantAsync(context.Principal, P.TenantA, PAPPermissions.Integration.Submit));
            Assert.False(await authorization.AuthorizePermissionInTenantAsync(context.Principal, P.TenantB, PAPPermissions.Integration.Create));
            // the interface role holds no permissions of human requesters or coordinators
            Assert.False(await authorization.AuthorizePermissionInTenantAsync(context.Principal, P.TenantA, PAPPermissions.Projects.Create));
            Assert.False(await authorization.AuthorizePermissionInTenantAsync(context.Principal, P.TenantA, PAPPermissions.Projects.RequestChanges));
        }

        [Fact]
        public async Task StagingImport_CreatesProjectInReviewInProposalTenant()
        {
            await EnsureServicePrincipalAsync();
            var externalId = $"proposal-{Guid.NewGuid():N}";

            using (var scope = fixture.Factory.Services.CreateScope())
            {
                var staging = scope.ServiceProvider.GetRequiredService<StagingContext>();
                staging.StagingProposals.Add(NewProposal(Guid.Parse(P.TenantA), externalId));
                await staging.SaveChangesAsync();
            }

            using (var scope = fixture.Factory.Services.CreateScope())
            {
                var consumer = scope.ServiceProvider.GetRequiredService<IStagingProposalConsumer>();
                await consumer.ProcessBatchAsync(CancellationToken.None);
            }

            using (var scope = fixture.Factory.Services.CreateScope())
            {
                var proposal = await scope.ServiceProvider.GetRequiredService<StagingContext>()
                    .StagingProposals.AsNoTracking().SingleAsync(x => x.ExternalRequestId == externalId);
                Assert.True(proposal.Status == IntegrationInboxStatus.Processed, proposal.LastError);

                var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
                pap.DisableTenantFilter = true;
                var project = await pap.Projects.Include(p => p.Requester).SingleAsync(p => p.ID == proposal.PapProjectId);
                Assert.Equal(P.TenantA, project.Tenant);
                Assert.Equal(ProjectStatus.Review, project.Status);
                Assert.Equal(PrincipalType.ServicePrincipal, project.Requester.PrincipalType);
            }
        }

        private static StagingProposal NewProposal(Guid tenantId, string externalId) => new()
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            SourceSystem = "FDPG",
            ExternalRequestId = externalId,
            CorrelationId = externalId,
            PayloadType = nameof(ProposalImportPayload),
            PayloadJson = IntegrationJsonSerializer.Serialize(new ProposalImportPayload
            {
                TenantId = tenantId,
                SourceSystem = "FDPG",
                ExternalRequestId = externalId,
                RawProposalId = externalId,
                Project = new ProjectImportPayload
                {
                    Name = $"Imported {externalId}",
                    Petname = $"import-{externalId[^6..]}",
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

        /// <summary>Import service principal with the interface role in tenant A only, plus its person.</summary>
        private async Task EnsureServicePrincipalAsync()
        {
            await SetupLock.WaitAsync();
            try
            {
                using var scope = fixture.Factory.Services.CreateScope();
                var services = scope.ServiceProvider;
                var identity = services.GetRequiredService<IdentityContext>();
                identity.DisableTenantFilter = true;

                await services.GetRequiredService<StagingContext>().Database.MigrateAsync();

                if (await identity.ServicePrincipals.AnyAsync(s => s.ClientId == ClientId))
                    return;

                // the role Integration is created by the migration MigrateRoleClaimsToCatalogV2
                var role = await services.GetRequiredService<RoleManager>().FindByNameAsync(StandardRolePermissions.IntegrationRole);

                var sp = new ServicePrincipal { ClientId = ClientId, DisplayName = "FDPG import" };
                identity.ServicePrincipals.Add(sp);
                identity.ServicePrincipalRoleTenants.Add(new ServicePrincipalRoleTenant
                {
                    ServicePrincipalId = sp.Id,
                    RoleId = role!.Id,
                    TenantId = P.TenantA
                });
                await identity.SaveChangesAsync();

                var pap = services.GetRequiredService<PAPContext>();
                pap.Persons.Add(new Person(sp.Id, "fdpg-import@pap.test")
                {
                    FirstName = "FDPG",
                    LastName = "Import",
                    PrincipalType = PrincipalType.ServicePrincipal,
                    LastUpdated = DateTime.UtcNow
                });
                await pap.SaveChangesAsync();
            }
            finally
            {
                SetupLock.Release();
            }
        }
    }
}
