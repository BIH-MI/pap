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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// S8 (B-05, F08): the tenant query filters are fail-closed. Only identity flows (login, registration,
    /// password reset) use a tenant-free lookup; own account data stays readable; pending registrations
    /// remain visible to approvers.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class TenantFilterTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        [Fact]
        public async Task ContextWithoutTenant_SeesNoProjectsAndNoUsers()
        {
            // e.g. a background job without service principal scope
            using var scope = fixture.Factory.Services.CreateScope();

            Assert.Empty(await scope.ServiceProvider.GetRequiredService<PAPContext>().Projects.ToListAsync());
            Assert.Empty(await scope.ServiceProvider.GetRequiredService<IdentityContext>().Users.ToListAsync());
        }

        [Fact]
        public async Task UserOfOtherTenant_IsNotVisibleInUserAdministration()
        {
            using var client = fixture.Factory.CreateClientFor(P.TenantAdminA.UserId);

            var details = await client.GetAsync($"/Users/Details/{P.CoordinatorB.UserId}");
            var index = await (await client.GetAsync("/Users")).Content.ReadAsStringAsync();

            // reported as a notification on the user list instead of a 404 page
            Assert.Equal(HttpStatusCode.Redirect, details.StatusCode);
            Assert.Equal("/Users", details.Headers.Location!.OriginalString);
            Assert.DoesNotContain(P.CoordinatorB.Email, index);
            Assert.Contains(P.CoordinatorA1.Email, index);
        }

        [Fact]
        public async Task PendingRegistration_IsVisibleToApprover()
        {
            var pending = await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"pending-{Guid.NewGuid():N}@extern.test");
            using (var scope = fixture.Factory.Services.CreateScope())
            {
                var identity = scope.ServiceProvider.GetRequiredService<IdentityContext>();
                identity.DisableTenantFilter = true;
                var user = await identity.Users.SingleAsync(u => u.Id == pending.UserId);
                user.IsApproved = false;
                await identity.SaveChangesAsync();
            }
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var details = await client.GetAsync($"/Users/Details/{pending.UserId}");
            var newUsers = await (await client.GetAsync("/Users?filter=new")).Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, details.StatusCode);
            Assert.Contains(pending.Email, newUsers);
            // without a tenant only the details with the approval dialog apply
            Assert.Contains($"/Users/Details/{pending.UserId}", newUsers);
            Assert.DoesNotContain($"/Users/Edit/{pending.UserId}", newUsers);
            Assert.DoesNotContain($"/UserRoles/Edit/{pending.UserId}", newUsers);
            Assert.DoesNotContain($"/UserTenants/Edit/{pending.UserId}", newUsers);

            // the approval dialog offers only the tenant of the coordinator and the roles he may assign there
            var dialog = await details.Content.ReadAsStringAsync();
            Assert.Contains($"value=\"{P.TenantA}\"", dialog);
            Assert.Contains("name=\"Tenants[0].TenantId\"", dialog);
            Assert.Contains("name=\"Tenants[0].SelectedRoleIds\"", dialog);
            Assert.DoesNotContain($"value=\"{P.TenantB}\"", dialog);
            Assert.Contains($">{PersonaSeeder.RoleRequester}</option>", dialog);
            Assert.DoesNotContain($">{PersonaSeeder.RoleAdministrator}</option>", dialog);
            Assert.DoesNotContain(">Integration</option>", dialog);

            // a direct call of the role management leads back to the user list with a notification
            var roles = await client.GetAsync($"/UserRoles/Edit/{pending.UserId}");
            Assert.Equal(HttpStatusCode.Redirect, roles.StatusCode);
            Assert.Equal("/Users", roles.Headers.Location!.OriginalString);
        }

        [Fact]
        public async Task OwnAccountPages_RemainAvailable()
        {
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Identity/Manage")).StatusCode);
        }

        [Fact]
        public async Task Login_WithCookie_KeepsPermissionsAcrossRequests()
        {
            // real cookie login; the security stamp is validated on every request in the test host
            using var client = fixture.Factory.CreateClientFor(null);

            var login = await client.PostFormAsync("/Identity/Account/Login", "/Identity/Account/Login",
            [
                new("Email", P.Requester.Email),
                new("Password", PersonaSeeder.Password),
                new("IsLogin", "true"),
            ]);
            Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
            Assert.DoesNotContain("/Identity/Account/Login", login.Headers.Location!.OriginalString);

            var first = await client.GetAsync("/Project/Initiate");
            var second = await client.GetAsync($"/Project/Details/{P.DraftProjectA}");

            Assert.Equal(HttpStatusCode.OK, first.StatusCode);
            Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        }

        [Fact]
        public async Task PasswordReset_FindsUserWithoutTenantContext()
        {
            using var client = fixture.Factory.CreateClientFor(null);
            var before = fixture.Factory.Emails.SentTo(P.Requester.Email).Count;

            await client.PostFormAsync("/Identity/Account/ForgotPassword", "/Identity/Account/ForgotPassword",
                [new("Email", P.Requester.Email)]);

            Assert.True(fixture.Factory.Emails.SentTo(P.Requester.Email).Count > before);
        }
    }
}
