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
using PAP.Domain.Models.PAP.User;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// F05: coordinators see no drafts of human requesters, except the drafts they are assigned to (returned for
    /// correction); drafts of service principals are listed, because only coordinators correct them.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class CoordinatorProjectListTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private async Task<int> ServicePrincipalPersonAsync()
        {
            var sp = await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"import-{Guid.NewGuid():N}@pap.test");
            using var scope = fixture.Factory.Services.CreateScope();
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;
            var person = await pap.Persons.SingleAsync(p => p.ID == sp.PersonId);
            person.PrincipalType = PrincipalType.ServicePrincipal;
            await pap.SaveChangesAsync();
            return sp.PersonId;
        }

        [Fact]
        public async Task Drafts_OfServicePrincipalsListed_ReturnedDraftsOnlyInTheirOwnFilter()
        {
            var suffix = Guid.NewGuid().ToString("N");
            var spDraft = $"SP draft {suffix}";
            var assignedDraft = $"Assigned draft {suffix}";
            var foreignDraft = $"Foreign draft {suffix}";
            await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, spDraft, P.TenantA, await ServicePrincipalPersonAsync(),
                ProjectStatus.Draft, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId);
            await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, assignedDraft, P.TenantA, P.Requester.PersonId,
                ProjectStatus.Draft, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId);
            await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, foreignDraft, P.TenantA, P.Requester.PersonId,
                ProjectStatus.Draft);
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var all = await (await client.GetAsync("/Project?filter=All")).Content.ReadAsStringAsync();
            var assigned = await (await client.GetAsync("/Project?filter=Assigned")).Content.ReadAsStringAsync();
            var returned = await (await client.GetAsync("/Project?filter=ReturnedForCorrection")).Content.ReadAsStringAsync();

            // drafts of service principals: corrected by the coordinators, always listed
            Assert.Contains(spDraft, all);
            Assert.Contains(spDraft, assigned);
            Assert.DoesNotContain(spDraft, returned);
            // a draft of a human requester returned for correction: only in its own filter (P3)
            Assert.DoesNotContain(assignedDraft, all);
            Assert.DoesNotContain(assignedDraft, assigned);
            Assert.Contains(assignedDraft, returned);
            // a draft never submitted: nowhere for coordinators
            Assert.DoesNotContain(foreignDraft, all);
            Assert.DoesNotContain(foreignDraft, assigned);
            Assert.DoesNotContain(foreignDraft, returned);
        }

        [Fact]
        public async Task OtherCoordinatorOfTheTenant_SeesServicePrincipalDraftsButNotForeignAssignedDrafts()
        {
            var suffix = Guid.NewGuid().ToString("N");
            var spDraft = $"SP draft {suffix}";
            var assignedDraft = $"Assigned draft {suffix}";
            await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, spDraft, P.TenantA, await ServicePrincipalPersonAsync(),
                ProjectStatus.Draft, P.CoordinatorA1.PersonId, P.CoordinatorA1.PersonId);
            await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, assignedDraft, P.TenantA, P.Requester.PersonId,
                ProjectStatus.Draft, P.CoordinatorA1.PersonId, P.CoordinatorA1.PersonId);
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA2.UserId);

            var all = await (await client.GetAsync("/Project?filter=All")).Content.ReadAsStringAsync();
            var returned = await (await client.GetAsync("/Project?filter=ReturnedForCorrection")).Content.ReadAsStringAsync();

            Assert.Contains(spDraft, all);
            Assert.DoesNotContain(assignedDraft, all);
            Assert.DoesNotContain(assignedDraft, returned);
        }
    }
}
