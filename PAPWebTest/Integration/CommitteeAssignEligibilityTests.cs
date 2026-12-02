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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Person;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// A saved committee list keeps members who lost their eligibility after it was saved. The assignment form must not
    /// offer them, and a rejected assignment must keep the input and name the persons.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class CommitteeAssignEligibilityTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private Task<int> ReviewProjectAsync() =>
            PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Assign {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, ProjectStatus.Review, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId);

        /// <summary>A person who can read projects in tenant A but cannot vote: not an eligible committee member.</summary>
        private Task<PersonaUser> IneligibleAsync() =>
            PersonaSeeder.CreateTestUserWithPermissionsAsync(fixture.Factory.Services, P.TenantA, PAPPermissions.Projects.View);

        private async Task<int> ListAsync(params int[] members)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<PAPContext>().DisableTenantFilter = true;
            var list = await scope.ServiceProvider.GetRequiredService<PersonManager>()
                .CreateGremiumListAsync($"List {Guid.NewGuid():N}", members, P.TenantA);
            return list.Id;
        }

        private async Task<string> FullNameAsync(int personId)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;
            return (await pap.Persons.AsNoTracking().SingleAsync(p => p.ID == personId)).FullName;
        }

        private async Task<int> VotesAsync(int projectId)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;
            return await pap.Votes.CountAsync(v => v.ProjectID == projectId);
        }

        [Fact]
        public async Task SavedList_OffersOnlyEligibleMembers()
        {
            var ineligible = await IneligibleAsync();
            var listId = await ListAsync(P.CommitteeMemberA.PersonId, ineligible.PersonId);
            var projectId = await ReviewProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var page = await client.GetHtmlAsync($"/Committee/Assign/{projectId}");

            var listMembers = page.QuerySelectorAll($"#committeeSelect option[data-parent='group-{listId}']")
                .OfType<IHtmlOptionElement>().ToDictionary(o => int.Parse(o.Value));
            Assert.False(listMembers[P.CommitteeMemberA.PersonId].IsDisabled);
            Assert.True(listMembers[ineligible.PersonId].IsDisabled);
            Assert.Contains("ineligible-member", listMembers[ineligible.PersonId].ClassList);
        }

        [Fact]
        public async Task RejectedAssignment_KeepsTheInput_AndNamesTheIneligiblePerson()
        {
            var ineligible = await IneligibleAsync();
            var projectId = await ReviewProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var response = await client.PostFormAsync($"/Committee/Assign/{projectId}", $"/Committee/Assign/{projectId}",
            [
                new("ID", projectId.ToString()),
                new("CommitteeMembers", P.CommitteeMemberA.PersonId.ToString()),
                new("CommitteeMembers", ineligible.PersonId.ToString()),
                new("Comment", "keep this comment")
            ]);

            // the form again instead of a redirect to an empty form; nothing assigned
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(0, await VotesAsync(projectId));

            var html = await response.Content.ReadAsStringAsync();
            var page = new AngleSharp.Html.Parser.HtmlParser().ParseDocument(html);
            var selected = page.QuerySelectorAll("#committeeSelect option").OfType<IHtmlOptionElement>()
                .Where(o => o.IsSelected).Select(o => int.Parse(o.Value)).ToHashSet();
            Assert.Contains(P.CommitteeMemberA.PersonId, selected);
            Assert.Equal("keep this comment", (page.QuerySelector("textarea[name='Comment']") as IHtmlTextAreaElement)!.Value);
            Assert.Contains(await FullNameAsync(ineligible.PersonId), html);
        }

        /// <summary>
        /// "At least one member" is a FluentValidation rule (OpenCommitteeValidator); [Required] does not reject an
        /// empty array. It reaches the model state through FluentValidationFilter.
        /// </summary>
        [Fact]
        public async Task AssignmentWithoutMembers_IsRejected()
        {
            var projectId = await ReviewProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var response = await client.PostFormAsync($"/Committee/Assign/{projectId}", $"/Committee/Assign/{projectId}",
            [
                new("ID", projectId.ToString()),
                new("Comment", "no members")
            ]);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(0, await VotesAsync(projectId));
        }

        [Fact]
        public async Task EligibleMembers_AreAssigned()
        {
            var projectId = await ReviewProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var response = await client.PostFormAsync($"/Committee/Assign/{projectId}", $"/Committee/Assign/{projectId}",
            [
                new("ID", projectId.ToString()),
                new("CommitteeMembers", P.CommitteeMemberA.PersonId.ToString()),
                new("Comment", "note")
            ]);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal(1, await VotesAsync(projectId));
        }
    }
}
