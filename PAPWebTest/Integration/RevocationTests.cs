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
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Authorization.Access;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Role;
using PAP.Web.Shared.Tenant;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// S9 (variant A, F16): rights are resolved per request; revoking roles, role permissions or the account
    /// applies with the next request of an existing cookie session, without waiting for the security stamp check.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RevocationTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private async Task<HttpClient> LoginAsync(string email)
        {
            var client = fixture.Factory.CreateClientFor(null);
            var login = await client.PostFormAsync("/Identity/Account/Login", "/Identity/Account/Login",
            [
                new("Email", email),
                new("Password", PersonaSeeder.Password),
                new("IsLogin", "true"),
            ]);
            Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
            Assert.DoesNotContain("/Identity/Account/Login", login.Headers.Location!.OriginalString);
            return client;
        }

        private async Task WithServicesAsync(Func<IServiceProvider, Task> action)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<IdentityContext>().DisableTenantFilter = true;
            await action(scope.ServiceProvider);
        }

        [Fact]
        public async Task RemovedRole_AppliesWithNextRequestOfExistingSession()
        {
            var user = await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"revoke-role-{Guid.NewGuid():N}@pap.test",
                (PersonaSeeder.RoleCoordinator, P.TenantA));
            using var client = await LoginAsync(user.Email);
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Project")).StatusCode);

            await WithServicesAsync(s => s.GetRequiredService<IUserRoleTenantManager>()
                .RemoveRoleFromUserInTenantAsync(user.UserId, PersonaSeeder.RoleCoordinator, P.TenantA));

            Assert.NotEqual(HttpStatusCode.OK, (await client.GetAsync("/Project")).StatusCode);
        }

        [Fact]
        public async Task RemovedRolePermission_AppliesToAllHoldersWithNextRequest()
        {
            var roleName = $"Temp{Guid.NewGuid():N}";
            await WithServicesAsync(async s =>
            {
                await s.GetRequiredService<RoleManager>().CreateAsync(new ApplicationRole(roleName, roleName) { AssignmentLevel = RoleAssignmentLevel.Process });
                await s.GetRequiredService<PermissionManager>().AddToPermissionAsync(roleName, LegacyPermissions.CreateRequests);
            });
            var user = await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"revoke-perm-{Guid.NewGuid():N}@pap.test",
                (roleName, P.TenantA));
            using var client = await LoginAsync(user.Email);
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Project/Initiate")).StatusCode);

            await WithServicesAsync(s => s.GetRequiredService<PermissionManager>().RemoveFromPermissionAsync(roleName, LegacyPermissions.CreateRequests));

            Assert.NotEqual(HttpStatusCode.OK, (await client.GetAsync("/Project/Initiate")).StatusCode);
        }

        [Fact]
        public async Task DeactivatedAccount_IsSignedOutWithNextRequest()
        {
            var user = await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"deactivate-{Guid.NewGuid():N}@pap.test",
                (PersonaSeeder.RoleRequester, P.TenantA));
            using var client = await LoginAsync(user.Email);
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Project/Initiate")).StatusCode);

            await WithServicesAsync(async s =>
            {
                var users = s.GetRequiredService<UserManager<ApplicationUser>>();
                var entity = (await users.FindByIdAsync(user.UserId))!;
                entity.IsLockedOutPermanent = true;
                await users.UpdateAsync(entity);
            });

            var response = await client.GetAsync("/Project/Initiate");
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Contains("/Identity/Account/Login", response.Headers.Location!.OriginalString);
        }

        [Fact]
        public async Task OrdinaryRequests_DoNotInvalidateTheAccessCache()
        {
            // every request updates the last activity of the user; this must not clear the cache
            var invalidator = fixture.Factory.Services.GetRequiredService<AccessCacheInvalidator>();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);
            await client.GetAsync("/Project");
            var userGeneration = invalidator.UserGeneration(P.CoordinatorA1.UserId);

            await client.GetAsync("/Project");
            await client.GetAsync($"/Project/Details/{P.CommitteeProjectA}");

            Assert.Equal(userGeneration, invalidator.UserGeneration(P.CoordinatorA1.UserId));
        }
    }
}
