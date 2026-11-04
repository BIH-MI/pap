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

using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Projects;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// P1-4 (4.3, E-3): eligible coordinators and committee members are derived from named permission sets in the
    /// tenant, for approved and not locked accounts only.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class EligibilityTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private async Task<List<string>> EligibleAsync(IReadOnlyCollection<string> profile, string tenantId)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            // without a request the tenant filter is closed; the application always queries within a user or interface scope
            scope.ServiceProvider.GetRequiredService<IdentityContext>().DisableTenantFilter = true;
            var users = await scope.ServiceProvider.GetRequiredService<PermissionManager>().GetUsersWithAllPermissionsAsync(profile, tenantId);
            return [.. users.Select(u => u.Id)];
        }

        [Fact]
        public async Task Coordinators_AreEligibleOnlyInTheirTenant()
        {
            var tenantA = await EligibleAsync(EligibilityProfiles.Coordinator, P.TenantA);

            Assert.Contains(P.CoordinatorA1.UserId, tenantA);
            Assert.Contains(P.CoordinatorA2.UserId, tenantA);
            Assert.DoesNotContain(P.CoordinatorB.UserId, tenantA);
            // coordinator in tenant B only, requester in tenant A
            Assert.DoesNotContain(P.RequesterACoordinatorB.UserId, tenantA);
        }

        [Fact]
        public async Task DeactivatedCoordinator_IsNotEligible()
        {
            Assert.DoesNotContain(P.DeactivatedCoordinatorA.UserId, await EligibleAsync(EligibilityProfiles.Coordinator, P.TenantA));
        }

        [Fact]
        public async Task PartialCoordinatorProfile_IsNotEligible()
        {
            // all of the core set except Projects.Reject
            var partial = await PersonaSeeder.CreateTestUserWithPermissionsAsync(fixture.Factory.Services, P.TenantA,
                PAPPermissions.Projects.View, PAPPermissions.Projects.ListTenant, PAPPermissions.Projects.RequestChanges,
                PAPPermissions.Projects.Accept);
            var complete = await PersonaSeeder.CreateTestUserWithPermissionsAsync(fixture.Factory.Services, P.TenantA,
                [.. EligibilityProfiles.Coordinator]);

            var eligible = await EligibleAsync(EligibilityProfiles.Coordinator, P.TenantA);

            Assert.DoesNotContain(partial.UserId, eligible);
            Assert.Contains(complete.UserId, eligible);
        }

        [Fact]
        public async Task CoordinatorSelection_UsesTheProfile()
        {
            var complete = await PersonaSeeder.CreateTestUserWithPermissionsAsync(fixture.Factory.Services, P.TenantA,
                [.. EligibilityProfiles.Coordinator]);
            using var scope = fixture.Factory.Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<IdentityContext>().DisableTenantFilter = true;
            scope.ServiceProvider.GetRequiredService<PAPContext>().DisableTenantFilter = true;

            var persons = await scope.ServiceProvider.GetRequiredService<CoordinatorEligibility>().GetEligibleAsync(P.TenantA);

            Assert.Contains(persons, p => p.ID == complete.PersonId);
            Assert.DoesNotContain(persons, p => p.ID == P.CommitteeMemberA.PersonId);
        }

        [Fact]
        public async Task CommitteeMembers_NeedReadAndVotePermissionInTheTenant()
        {
            var voteOnly = await PersonaSeeder.CreateTestUserWithPermissionsAsync(fixture.Factory.Services, P.TenantA,
                PAPPermissions.Votes.CastOwn);

            var eligible = await EligibleAsync(EligibilityProfiles.CommitteeMember, P.TenantA);

            Assert.Contains(P.CommitteeMemberA.UserId, eligible);
            Assert.DoesNotContain(voteOnly.UserId, eligible);
            Assert.DoesNotContain(P.CommitteeMemberA.UserId, await EligibleAsync(EligibilityProfiles.CommitteeMember, P.TenantB));
        }
    }
}
