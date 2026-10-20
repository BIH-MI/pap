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
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// S6 (B-03, F20, F25): the standard requester role is granted by registration only to organisational
    /// accounts; external accounts get it on approval in the selected tenants, accounts created by an
    /// administrator or coordinator only in the creator's tenants.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RegistrationRoleTests(IntegrationFixture fixture)
    {
        private const string Password = "Register123$x";
        private Personas P => fixture.Personas;

        private async Task<(string? UserId, List<string> TenantIds)> RoleTenantsAsync(string email)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            var identity = scope.ServiceProvider.GetRequiredService<IdentityContext>();
            identity.DisableTenantFilter = true;
            var user = await identity.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Email == email);
            if (user is null)
                return (null, []);
            var tenants = await identity.Set<ApplicationUserRoleTenant>().AsNoTracking()
                .Where(r => r.UserId == user.Id).Select(r => r.TenantId).Distinct().ToListAsync();
            return (user.Id, tenants);
        }

        private async Task<HttpResponseMessage> SelfRegisterAsync(string email, string password, bool organisational)
        {
            using var client = fixture.Factory.CreateClientFor(null);
            return await client.PostFormAsync("/Identity/Account/Login", "/Identity/Account/Login",
            [
                new("Email", email),
                new("Password", password),
                new("ConfirmPassword", password),
                new("IsLogin", "false"),
                new("IsRegistration", "true"),
                new("Organisational", organisational ? "true" : "false"),
            ]);
        }

        [Fact]
        public async Task ExternalSelfRegistration_GetsNoRoleBeforeApproval()
        {
            var email = $"ext-{Guid.NewGuid():N}@extern.test";

            await SelfRegisterAsync(email, Password, organisational: false);

            var (userId, tenants) = await RoleTenantsAsync(email);
            Assert.NotNull(userId);
            Assert.Empty(tenants);
        }

        [Fact]
        public async Task OrganisationalSelfRegistration_GetsStandardRoleInAllTenants()
        {
            var username = $"org{Guid.NewGuid():N}"[..14];
            var ldapUser = FakeLdapService.Register(username, Password);

            await SelfRegisterAsync(username, Password, organisational: true);

            var (userId, tenants) = await RoleTenantsAsync(ldapUser.Email);
            Assert.NotNull(userId);
            Assert.Contains(P.TenantA, tenants);
            Assert.Contains(P.TenantB, tenants);
        }

        [Fact]
        public async Task CreatedByCoordinator_GetsStandardRoleOnlyInCreatorsTenants()
        {
            var email = $"created-{Guid.NewGuid():N}@extern.test";
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var response = await client.PostFormAsync("/Identity/Account/CreateUser", "/Project", [new("Email", email)]);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var (userId, tenants) = await RoleTenantsAsync(email);
            Assert.NotNull(userId);
            Assert.Equal([P.TenantA], tenants);
        }

        [Fact]
        public async Task Approval_GrantsStandardRoleOnlyInSelectedTenantsOfTheApprover()
        {
            var email = $"approve-{Guid.NewGuid():N}@extern.test";
            await SelfRegisterAsync(email, Password, organisational: false);
            var (userId, _) = await RoleTenantsAsync(email);

            string requesterRoleId;
            using (var scope = fixture.Factory.Services.CreateScope())
            {
                var roles = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
                requesterRoleId = (await roles.FindByNameAsync(PapWebFactory.StdRole))!.Id;
            }

            // coordinator of tenant A tries to approve into A and B
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);
            var response = await client.PostFormAsync($"/Users/Approve/{userId}", "/Project",
            [
                new("Tenants[0].TenantId", P.TenantA),
                new("Tenants[0].IsSelected", "true"),
                new("Tenants[0].SelectedRoleIds[0]", requesterRoleId),
                new("Tenants[1].TenantId", P.TenantB),
                new("Tenants[1].IsSelected", "true"),
                new("Tenants[1].SelectedRoleIds[0]", requesterRoleId),
            ]);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            var (_, tenants) = await RoleTenantsAsync(email);
            Assert.Equal([P.TenantA], tenants);
        }

        [Fact]
        public async Task Approval_DoesNotRemoveTenantsOutsideTheApproversScope()
        {
            // the requester persona has the requester role in A and B; a coordinator of A must not remove B
            var email = $"scope-{Guid.NewGuid():N}@extern.test";
            await SelfRegisterAsync(email, Password, organisational: false);
            var (userId, _) = await RoleTenantsAsync(email);
            using (var scope = fixture.Factory.Services.CreateScope())
            {
                scope.ServiceProvider.GetRequiredService<IdentityContext>().DisableTenantFilter = true;
                var roleTenants = scope.ServiceProvider.GetRequiredService<PAP.Web.Shared.Tenant.IUserRoleTenantManager>();
                await roleTenants.AssignRoleToUserInTenantAsync(userId!, PapWebFactory.StdRole, P.TenantB);
            }

            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);
            await client.PostFormAsync($"/Users/Approve/{userId}", "/Project",
            [
                new("Tenants[0].TenantId", P.TenantB),
                new("Tenants[0].IsSelected", "false"),
            ]);

            var (_, tenants) = await RoleTenantsAsync(email);
            Assert.Contains(P.TenantB, tenants);
        }
    }
}
