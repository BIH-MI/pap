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
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.Models.Identity;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Role;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// P1-1 (BR-044): the role editor offers and accepts only catalog v2 permissions and leaves legacy claims untouched.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class PermissionEditTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private async Task<string> CreateRoleAsync(params string[] permissions)
        {
            var name = $"P1Role{Guid.NewGuid():N}";
            using var scope = fixture.Factory.Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<RoleManager>()
                .CreateAsync(new ApplicationRole(name, name) { AssignmentLevel = RoleAssignmentLevel.Process });
            await scope.ServiceProvider.GetRequiredService<PermissionManager>().AddToPermissionAsync(name, permissions);
            return name;
        }

        private async Task<IList<string>> PermissionsAsync(string role)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            return await scope.ServiceProvider.GetRequiredService<PermissionManager>().GetPermissionsAsync(role);
        }

        private static List<KeyValuePair<string, string>> Form(string role, params (string Permission, bool Selected)[] rows)
        {
            var fields = new List<KeyValuePair<string, string>> { new("RoleName", role) };
            for (var i = 0; i < rows.Length; i++)
            {
                fields.Add(new($"RolePermissions[{i}].PermissionName", rows[i].Permission));
                fields.Add(new($"RolePermissions[{i}].Selected", rows[i].Selected ? "true" : "false"));
            }
            return fields;
        }

        [Fact]
        public async Task Editor_ListsExactlyTheCatalog()
        {
            var role = await CreateRoleAsync(LegacyPermissions.UpdateAllProjects, PAPPermissions.Projects.View);
            using var client = fixture.Factory.CreateClientFor(P.Admin.UserId);

            var document = await client.GetHtmlAsync($"/Permission/Edit?roleName={role}");
            var listed = document.QuerySelectorAll("input[type=hidden][name$='.PermissionName']")
                .Cast<IHtmlInputElement>().Select(i => i.Value).ToList();
            var checkedPermissions = document.QuerySelectorAll("input[type=checkbox][checked]")
                .Select(c => listed[int.Parse(c.GetAttribute("name")!.Split('[', ']')[1])]).ToList();

            Assert.Equal(PAPPermissions.AllPermissions.Order(), listed.Order());
            Assert.Equal([PAPPermissions.Projects.View], checkedPermissions);
            // descriptions come from the resources (OSS or branding), not the technical name
            Assert.Contains("Projektanfrage zur Korrektur zurückgeben", document.Body!.TextContent);
        }

        [Fact]
        public async Task Saving_ChangesCatalogPermissions_AndKeepsLegacyClaims()
        {
            var role = await CreateRoleAsync(LegacyPermissions.UpdateAllProjects, PAPPermissions.Projects.View);
            using var client = fixture.Factory.CreateClientFor(P.Admin.UserId);

            var response = await client.PostFormAsync($"/Permission/Edit/{role}", $"/Permission/Edit?roleName={role}",
                Form(role, (PAPPermissions.Projects.View, false), (PAPPermissions.Projects.Edit, true)));

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal(new[] { LegacyPermissions.UpdateAllProjects, PAPPermissions.Projects.Edit }.Order(), (await PermissionsAsync(role)).Order());
        }

        [Theory]
        [InlineData("Permission.Projects.Everything")]
        [InlineData(LegacyPermissions.UpdateAllStatus)]
        [InlineData(LegacyPermissions.UpdatePermissions)]
        public async Task Saving_RejectsPermissionsOutsideTheCatalog(string permission)
        {
            var role = await CreateRoleAsync(PAPPermissions.Projects.View);
            using var client = fixture.Factory.CreateClientFor(P.Admin.UserId);

            var response = await client.PostFormAsync($"/Permission/Edit/{role}", $"/Permission/Edit?roleName={role}",
                Form(role, (PAPPermissions.Projects.Edit, true), (permission, true)));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal([PAPPermissions.Projects.View], await PermissionsAsync(role));
        }
    }
}
