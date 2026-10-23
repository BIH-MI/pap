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
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Role;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// P1-3a: project and status actions are decided by the catalog v2 permissions (Katalog_v2_Rollen).
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class CatalogProjectPermissionTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private async Task<PersonaUser> UserWithRoleAsync(params string[] permissions)
        {
            var role = $"P1a{Guid.NewGuid():N}";
            using (var scope = fixture.Factory.Services.CreateScope())
            {
                await scope.ServiceProvider.GetRequiredService<RoleManager>()
                    .CreateAsync(new ApplicationRole(role, role) { AssignmentLevel = RoleAssignmentLevel.Process });
                await scope.ServiceProvider.GetRequiredService<PermissionManager>().AddToPermissionAsync(role, permissions);
            }
            return await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"{role}@pap.test", (role, P.TenantA));
        }

        private async Task<bool> ProjectExistsAsync(int id)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;
            return await pap.Projects.AnyAsync(p => p.ID == id);
        }

        [Fact]
        public async Task Coordinator_CannotInitiateProjects()
        {
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/Project/Initiate")).StatusCode);
        }

        [Fact]
        public async Task DeleteProject_RequiresProjectsDelete()
        {
            var requester = await UserWithRoleAsync(PAPPermissions.Projects.View, PAPPermissions.Projects.Create, PAPPermissions.Projects.Edit);
            var id = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Draft {Guid.NewGuid():N}", P.TenantA,
                requester.PersonId, ProjectStatus.Draft);
            using var client = fixture.Factory.CreateClientFor(requester.UserId);

            var response = await client.PostFormAsync($"/Project/DeleteProject/{id}", "/Project?filter=My", []);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.True(await ProjectExistsAsync(id));
        }

        [Fact]
        public async Task Requester_SeesNoStatusHistory_CoordinatorDoes()
        {
            var id = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Review {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, ProjectStatus.Review, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId);
            using var requester = fixture.Factory.CreateClientFor(P.Requester.UserId);
            using var coordinator = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var requesterPage = await (await requester.GetAsync($"/Project/Details/{id}")).Content.ReadAsStringAsync();
            var coordinatorPage = await (await coordinator.GetAsync($"/Project/Details/{id}")).Content.ReadAsStringAsync();

            Assert.DoesNotContain("id=\"heading1\"", requesterPage);
            Assert.Contains("id=\"heading1\"", coordinatorPage);
        }

        [Fact]
        public async Task CoordinatorWithoutTenantList_SeesNoForeignProjects()
        {
            var user = await UserWithRoleAsync(PAPPermissions.Projects.View);
            var id = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Review {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, ProjectStatus.Review);
            using var client = fixture.Factory.CreateClientFor(user.UserId);

            var response = await client.GetAsync($"/Project/Details/{id}");

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        }
    }
}
