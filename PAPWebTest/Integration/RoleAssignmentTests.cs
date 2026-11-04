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

using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Role;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// S7 (A-01 to A-03, F07, F17): system administrator flag and limits of role assignment.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RoleAssignmentTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private Task<PersonaUser> NewUserAsync() =>
            PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"target-{Guid.NewGuid():N}@pap.test",
                (PersonaSeeder.RoleRequester, P.TenantA), (PersonaSeeder.RoleRequester, P.TenantB));

        private async Task<string> RoleIdAsync(string name)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            return (await scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>().FindByNameAsync(name))!.Id;
        }

        private async Task<List<string>> RolesAsync(string userId, string tenantId)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            var identity = scope.ServiceProvider.GetRequiredService<IdentityContext>();
            identity.DisableTenantFilter = true;
            return await identity.Set<ApplicationUserRoleTenant>().AsNoTracking()
                .Where(r => r.UserId == userId && r.TenantId == tenantId)
                .Select(r => r.Role.Name!).ToListAsync();
        }

        /// <summary>Sets the roles of the target in one tenant via UserRoles/Edit.</summary>
        private async Task<HttpResponseMessage> SetRolesAsync(string actorId, string targetId, string tenantId, params string[] roleNames)
        {
            var fields = new List<KeyValuePair<string, string>>
            {
                new("UserId", targetId),
                new("Tenants[0].TenantId", tenantId),
            };
            for (var i = 0; i < roleNames.Length; i++)
                fields.Add(new($"Tenants[0].SelectedRoleIds[{i}]", await RoleIdAsync(roleNames[i])));

            using var client = fixture.Factory.CreateClientFor(actorId);
            return await client.PostFormAsync($"/UserRoles/Edit/{targetId}", "/", fields);
        }

        private async Task<string> CreateRoleAsync(RoleAssignmentLevel level, params string[] permissions)
        {
            var name = $"Level{level}{Guid.NewGuid():N}";
            using var scope = fixture.Factory.Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<RoleManager>().CreateAsync(new ApplicationRole(name, name) { AssignmentLevel = level });
            await scope.ServiceProvider.GetRequiredService<PermissionManager>().AddToPermissionAsync(name, permissions);
            return name;
        }

        private Task<PersonaUser> ActorAsync(params string[] roles) =>
            PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"actor-{Guid.NewGuid():N}@pap.test",
                [.. roles.Select(r => (r, P.TenantA))]);

        // ---- variant A (P1-3d): administrator roles are assigned by holders of an administrator role ----------

        [Fact]
        public async Task MisclassifiedRoleWithoutAssignRoles_DoesNotMakeAnAdministrator()
        {
            var misclassified = await CreateRoleAsync(RoleAssignmentLevel.TenantAdmin, PAPPermissions.Projects.View);
            var actor = await ActorAsync(PersonaSeeder.RoleCoordinator, misclassified);
            var target = await NewUserAsync();

            var response = await SetRolesAsync(actor.UserId, target.UserId, P.TenantA, PersonaSeeder.RoleRequester, PersonaSeeder.RoleAdministrator);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.DoesNotContain(PersonaSeeder.RoleAdministrator, await RolesAsync(target.UserId, P.TenantA));
        }

        [Fact]
        public async Task CustomAdministratorRoleWithAssignRoles_AssignsAdministratorRoles()
        {
            var admin = await CreateRoleAsync(RoleAssignmentLevel.TenantAdmin, PAPPermissions.Users.View, PAPPermissions.Users.AssignRoles);
            var actor = await ActorAsync(admin);
            var target = await NewUserAsync();

            var response = await SetRolesAsync(actor.UserId, target.UserId, P.TenantA, PersonaSeeder.RoleRequester, PersonaSeeder.RoleAdministrator);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Contains(PersonaSeeder.RoleAdministrator, await RolesAsync(target.UserId, P.TenantA));
        }

        [Fact]
        public async Task LegacyRoleAssignmentPermissions_NoLongerSuffice()
        {
            var legacy = await CreateRoleAsync(RoleAssignmentLevel.TenantAdmin,
                LegacyPermissions.UpdateUserRoles, LegacyPermissions.UpdateAllUserRoles, LegacyPermissions.ViewUsers);
            var actor = await ActorAsync(legacy);
            var target = await NewUserAsync();

            var response = await SetRolesAsync(actor.UserId, target.UserId, P.TenantA, PersonaSeeder.RoleRequester, PersonaSeeder.RoleVoter);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.DoesNotContain(PersonaSeeder.RoleVoter, await RolesAsync(target.UserId, P.TenantA));
        }

        [Fact]
        public async Task UserList_ShowsAdministratorsOnlyToAdministrators()
        {
            using var coordinator = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);
            using var tenantAdmin = fixture.Factory.CreateClientFor(P.TenantAdminA.UserId);

            var coordinatorPage = await (await coordinator.GetAsync("/Users")).Content.ReadAsStringAsync();
            var tenantAdminPage = await (await tenantAdmin.GetAsync("/Users")).Content.ReadAsStringAsync();

            Assert.Contains(P.CoordinatorA2.Email, coordinatorPage);
            Assert.DoesNotContain(P.TenantAdminA.Email, coordinatorPage);
            Assert.Contains(P.CoordinatorA1.Email, tenantAdminPage);
            // system administrators are listed for system administrators only
            Assert.DoesNotContain(P.Admin.Email, tenantAdminPage);
        }

        [Fact]
        public async Task SystemAdministratorBootstrap_GrantsAdministratorInAllTenants()
        {
            // K-10: an existing account that becomes system administrator gets the role Administrator everywhere
            var user = await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"bootstrap-{Guid.NewGuid():N}@pap.test",
                (PersonaSeeder.RoleRequester, P.TenantA));
            using (var scope = fixture.Factory.Services.CreateScope())
                await PAP.Web.Data.SeedData.GrantAdministratorInAllTenantsAsync(scope.ServiceProvider, user.UserId);

            Assert.Contains(PersonaSeeder.RoleAdministrator, await RolesAsync(user.UserId, P.TenantA));
            Assert.Contains(PersonaSeeder.RoleAdministrator, await RolesAsync(user.UserId, P.TenantB));
            Assert.Contains(PersonaSeeder.RoleRequester, await RolesAsync(user.UserId, P.TenantA));
        }

        [Fact]
        public async Task InitialAdministrator_IsSystemAdmin()
        {
            using var scope = fixture.Factory.Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<IdentityContext>().DisableTenantFilter = true;
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            Assert.True((await users.FindByIdAsync(P.Admin.UserId))!.IsSystemAdmin);
        }

        [Fact]
        public async Task TenantAdmin_AssignsAdministratorRoleInOwnTenant()
        {
            var target = await NewUserAsync();

            var response = await SetRolesAsync(P.TenantAdminA.UserId, target.UserId, P.TenantA, PersonaSeeder.RoleRequester, PersonaSeeder.RoleAdministrator);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Contains(PersonaSeeder.RoleAdministrator, await RolesAsync(target.UserId, P.TenantA));
        }

        [Fact]
        public async Task TenantAdmin_CannotAssignRolesInOtherTenant()
        {
            var target = await NewUserAsync();

            await SetRolesAsync(P.TenantAdminA.UserId, target.UserId, P.TenantB, PersonaSeeder.RoleRequester, PersonaSeeder.RoleAdministrator);

            Assert.DoesNotContain(PersonaSeeder.RoleAdministrator, await RolesAsync(target.UserId, P.TenantB));
        }

        [Fact]
        public async Task Coordinator_CannotAssignAdministratorRole()
        {
            var target = await NewUserAsync();

            var response = await SetRolesAsync(P.CoordinatorA1.UserId, target.UserId, P.TenantA, PersonaSeeder.RoleRequester, PersonaSeeder.RoleAdministrator);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.DoesNotContain(PersonaSeeder.RoleAdministrator, await RolesAsync(target.UserId, P.TenantA));
        }

        [Fact]
        public async Task Coordinator_AssignsCommitteeAndCoordinatorRoleInOwnTenant()
        {
            var target = await NewUserAsync();

            var response = await SetRolesAsync(P.CoordinatorA1.UserId, target.UserId, P.TenantA,
                PersonaSeeder.RoleRequester, PersonaSeeder.RoleVoter, PersonaSeeder.RoleCoordinator);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            var roles = await RolesAsync(target.UserId, P.TenantA);
            Assert.Contains(PersonaSeeder.RoleVoter, roles);
            Assert.Contains(PersonaSeeder.RoleCoordinator, roles);
        }

        [Fact]
        public async Task Coordinator_CannotRemoveAdministratorRoleOfOthers()
        {
            var target = await NewUserAsync();
            await SetRolesAsync(P.TenantAdminA.UserId, target.UserId, P.TenantA, PersonaSeeder.RoleRequester, PersonaSeeder.RoleAdministrator);

            var response = await SetRolesAsync(P.CoordinatorA1.UserId, target.UserId, P.TenantA, PersonaSeeder.RoleRequester);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Contains(PersonaSeeder.RoleAdministrator, await RolesAsync(target.UserId, P.TenantA));
        }

        [Fact]
        public async Task User_CannotChangeOwnRoles()
        {
            var self = await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"self-{Guid.NewGuid():N}@pap.test",
                (PersonaSeeder.RoleCoordinator, P.TenantA));

            var response = await SetRolesAsync(self.UserId, self.UserId, P.TenantA, PersonaSeeder.RoleCoordinator, PersonaSeeder.RoleVoter);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.DoesNotContain(PersonaSeeder.RoleVoter, await RolesAsync(self.UserId, P.TenantA));
        }

        [Fact]
        public async Task Coordinator_CannotApproveWithAdministratorRole()
        {
            var target = await NewUserAsync();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var response = await client.PostFormAsync($"/Users/Approve/{target.UserId}", "/",
            [
                new("Tenants[0].TenantId", P.TenantA),
                new("Tenants[0].IsSelected", "true"),
                new("Tenants[0].SelectedRoleIds[0]", await RoleIdAsync(PersonaSeeder.RoleRequester)),
                new("Tenants[0].SelectedRoleIds[1]", await RoleIdAsync(PersonaSeeder.RoleAdministrator)),
            ]);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.DoesNotContain(PersonaSeeder.RoleAdministrator, await RolesAsync(target.UserId, P.TenantA));
        }

        [Theory]
        [InlineData("/Permission/Edit?roleName=Coordinator")]
        [InlineData("/Roles/Edit/{coordinator}")]
        public async Task GlobalRoleManagement_OnlyForSystemAdmin(string url)
        {
            url = url.Replace("{coordinator}", await RoleIdAsync(PersonaSeeder.RoleCoordinator));
            using var tenantAdmin = fixture.Factory.CreateClientFor(P.TenantAdminA.UserId);
            using var systemAdmin = fixture.Factory.CreateClientFor(P.Admin.UserId);

            Assert.Equal(HttpStatusCode.Forbidden, (await tenantAdmin.GetAsync(url)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await systemAdmin.GetAsync(url)).StatusCode);
        }

        [Fact]
        public async Task SystemAdminAccount_CannotBeEditedByTenantAdmin()
        {
            using var client = fixture.Factory.CreateClientFor(P.TenantAdminA.UserId);

            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync($"/Users/Edit/{P.Admin.UserId}")).StatusCode);
        }
    }
}
