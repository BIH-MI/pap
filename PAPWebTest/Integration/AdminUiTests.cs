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
using AngleSharp.Html.Dom;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.Models.Identity;
using PAP.Domain.DAL;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// Pages of the user, role, permission and worker administration render with the card layout and keep their bindings.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class AdminUiTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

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

        [Fact]
        public async Task AdminPages_RenderTheNewLayout()
        {
            using var client = fixture.Factory.CreateClientFor(P.Admin.UserId);
            var roleId = await RoleIdAsync(PersonaSeeder.RoleCoordinator);

            var details = await client.GetHtmlAsync($"/Users/Details/{P.TemporarilyLockedRequesterA.UserId}");
            Assert.NotNull(details.QuerySelector(".pap-avatar"));
            Assert.NotNull(details.QuerySelector(".pap-badge-soft-warning")); // locked until …

            var edit = await client.GetHtmlAsync($"/Users/Edit/{P.Requester.UserId}");
            foreach (var field in new[] { "Id", "IsApproved", "EmailConfirmed", "TwoFactorEnabled", "LockoutEnabled", "LockoutEnd", "AccessFailedCount", "LockoutPermanent", "FirstName", "LastName", "Email", "Language", "AcademicTitle" })
                Assert.NotNull(edit.QuerySelector($"#editUserForm [name='{field}']"));

            var roles = await client.GetHtmlAsync($"/UserRoles/Edit/{P.Requester.UserId}");
            Assert.NotEmpty(roles.QuerySelectorAll("input.role-toggle[name$='.SelectedRoleIds']"));

            var permissions = await client.GetHtmlAsync($"/Permission/Edit?roleName={PersonaSeeder.RoleCoordinator}");
            Assert.NotEmpty(permissions.QuerySelectorAll(".permission-group .group-switch"));

            var role = await client.GetHtmlAsync($"/Roles/Details/{roleId}");
            Assert.Contains("Koordinator", role.QuerySelector(".pap-badge-soft-success")?.TextContent ?? "");

            var worker = await client.GetHtmlAsync("/WorkerAdmin");
            Assert.NotNull(worker.QuerySelector(".spinner-grow.text-success.worker-running")); // running worker: pulsing green spinner
            Assert.Null(worker.QuerySelector(".status-dot"));

            // the icons are embedded svgs, not the icon font
            foreach (var page in new[] { details, edit, roles, permissions, role, worker })
            {
                Assert.NotEmpty(page.QuerySelectorAll("#infocallout ~ * svg.pap-bi"));
                Assert.Empty(page.QuerySelectorAll("#infocallout ~ * i.bi").Select(i => i.OuterHtml));
            }
        }

        [Fact]
        public async Task RoleEditor_KeepsRolesTheEditorMayNotChange()
        {
            var target = await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"target-{Guid.NewGuid():N}@pap.test",
                (PersonaSeeder.RoleRequester, P.TenantA), (PersonaSeeder.RoleAdministrator, P.TenantA));
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);
            var url = $"/UserRoles/Edit/{target.UserId}";
            var adminRoleId = await RoleIdAsync(PersonaSeeder.RoleAdministrator);

            // the administrator role is shown locked and posted unchanged with the form
            var page = await client.GetHtmlAsync(url);
            var locked = page.QuerySelectorAll("input.role-locked").Cast<IHtmlInputElement>().Select(i => i.Value).ToList();
            Assert.Equal([adminRoleId], locked);
            Assert.Empty(page.QuerySelectorAll($"input.role-toggle[value='{adminRoleId}']"));

            var fields = new List<KeyValuePair<string, string>> { new("UserId", target.UserId) };
            foreach (var input in page.QuerySelectorAll("#userRolesForm input").Cast<IHtmlInputElement>())
            {
                if (input.Name is null || input.Name == "UserId" || input.Name == "AntiforgeryFieldname")
                    continue;
                if (input.Type == "checkbox" && !input.IsChecked)
                    continue;
                fields.Add(new(input.Name, input.Value));
            }
            fields.Add(new("Tenants[0].SelectedRoleIds", await RoleIdAsync(PersonaSeeder.RoleVoter)));

            var response = await client.PostFormAsync(url, url, fields);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            var roles = await RolesAsync(target.UserId, P.TenantA);
            Assert.Contains(PersonaSeeder.RoleAdministrator, roles);
            Assert.Contains(PersonaSeeder.RoleVoter, roles);
        }
    }
}
