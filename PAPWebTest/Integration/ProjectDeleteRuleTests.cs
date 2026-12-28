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

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// P2: the requester can delete a draft only while it was never submitted (Project.WasSubmitted), whatever the
    /// number of timeline entries; a draft returned for correction stays.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ProjectDeleteRuleTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private async Task<int> DraftAsync(bool returnedForCorrection)
        {
            var id = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Draft {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, returnedForCorrection ? ProjectStatus.Review : ProjectStatus.Draft,
                returnedForCorrection ? P.CoordinatorA1.PersonId : null, returnedForCorrection ? P.CoordinatorA2.PersonId : null);

            using var scope = fixture.Factory.Services.CreateScope();
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;
            var project = await pap.Projects.Include(p => p.Timeline).SingleAsync(p => p.ID == id);
            // a second draft entry: the old rule (fewer than two timeline entries) would refuse both cases
            project.Status = ProjectStatus.Draft;
            project.Timeline.Add(new ProjectTimeline { Status = ProjectStatus.Draft, CreationDate = DateTimeOffset.UtcNow });
            await pap.SaveChangesAsync();
            return id;
        }

        private async Task<bool> ExistsAsync(int id)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;
            return await pap.Projects.AnyAsync(p => p.ID == id);
        }

        private async Task<string> DeleteAsync(int id)
        {
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);
            var response = await client.PostFormAsync($"/Project/DeleteProject/{id}", "/Project?filter=My", []);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        [Fact]
        public async Task NeverSubmittedDraft_IsDeleted()
        {
            var id = await DraftAsync(returnedForCorrection: false);

            Assert.Equal("true", await DeleteAsync(id));
            Assert.False(await ExistsAsync(id));
        }

        [Fact]
        public async Task DraftReturnedForCorrection_IsKept()
        {
            var id = await DraftAsync(returnedForCorrection: true);

            Assert.Equal("false", await DeleteAsync(id));
            Assert.True(await ExistsAsync(id));
        }
    }
}
