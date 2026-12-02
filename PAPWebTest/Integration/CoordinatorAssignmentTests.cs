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
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// S11 (R-08, V05): both coordinators are assigned together, once, to a submitted project without coordinators;
    /// selection list and POST use the same eligibility; invitations only after a successful assignment.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class CoordinatorAssignmentTests(IntegrationFixture fixture)
    {
        private const string Invitation = "InviteCoordinatorProjectAsync";
        private Personas P => fixture.Personas;

        private Task<int> SubmittedProjectAsync() =>
            PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Assign {Guid.NewGuid():N}", P.TenantA, P.Requester.PersonId, ProjectStatus.Review);

        private async Task<(int? Primary, int? Secondary)> CoordinatorsAsync(int projectId)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;
            var project = await pap.Projects.AsNoTracking()
                .Include(p => p.PrimaryCoordinator).Include(p => p.SecondaryCoordinator)
                .SingleAsync(p => p.ID == projectId);
            return (project.PrimaryCoordinator?.ID, project.SecondaryCoordinator?.ID);
        }

        private int Invitations() => fixture.Factory.Emails.Sent.Count(m => m.Kind == Invitation);

        private static List<KeyValuePair<string, string>> Form(int projectId, int primary, int secondary, string token) =>
        [
            new("ID", projectId.ToString()),
            new("SelectedPrimaryCoordinatorID", primary.ToString()),
            new("SelectedSecondaryCoordinatorID", secondary.ToString()),
            new(HttpTestExtensions.AntiforgeryField, token),
        ];

        private static async Task<HttpResponseMessage> AssignAsync(HttpClient client, int projectId, int primary, int secondary)
        {
            var token = await client.GetAntiforgeryTokenAsync("/Project");
            return await client.PostAsync("/Project/AssignCoordinators", new FormUrlEncodedContent(Form(projectId, primary, secondary, token)));
        }

        [Fact]
        public async Task SelectionList_ContainsOnlyEligibleCoordinatorsOfTheTenant()
        {
            var projectId = await SubmittedProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var html = await (await client.GetAsync($"/Project/AssignCoordinators/{projectId}")).Content.ReadAsStringAsync();

            Assert.Contains($"value=\"{P.CoordinatorA2.PersonId}\"", html);
            Assert.DoesNotContain($"value=\"{P.CoordinatorB.PersonId}\"", html);
            Assert.DoesNotContain($"value=\"{P.DeactivatedCoordinatorA.PersonId}\"", html);
        }

        [Fact]
        public async Task Coordinator_AssignsBothCoordinators_AndBothAreInvited()
        {
            var projectId = await SubmittedProjectAsync();
            var invitations = Invitations();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var response = await AssignAsync(client, projectId, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal((P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId), await CoordinatorsAsync(projectId));
            Assert.Equal(invitations + 2, Invitations());
        }

        [Fact]
        public async Task SamePersonTwice_IsRejectedWithoutChangeAndMail()
        {
            var projectId = await SubmittedProjectAsync();
            var invitations = Invitations();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var response = await AssignAsync(client, projectId, P.CoordinatorA1.PersonId, P.CoordinatorA1.PersonId);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal((null, null), await CoordinatorsAsync(projectId));
            Assert.Equal(invitations, Invitations());
            // the message of the FluentValidation rule (ProjectCoordiatorValidator), added by FluentValidationFilter
            var text = new AngleSharp.Html.Parser.HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync()).Body!.TextContent;
            Assert.True(text.Contains("Wählen Sie unterschiedliche Koordinatoren.") || text.Contains("Select different coordinators."));
        }

        [Fact]
        public async Task CoordinatorOfOtherTenant_IsRejectedAsCandidate()
        {
            var projectId = await SubmittedProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var response = await AssignAsync(client, projectId, P.CoordinatorA1.PersonId, P.CoordinatorB.PersonId);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal((null, null), await CoordinatorsAsync(projectId));
        }

        [Fact]
        public async Task AssignedProject_CannotBeReassigned()
        {
            var projectId = await SubmittedProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);
            await AssignAsync(client, projectId, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId);
            var invitations = Invitations();

            var response = await AssignAsync(client, projectId, P.CoordinatorA2.PersonId, P.CoordinatorA1.PersonId);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal((P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId), await CoordinatorsAsync(projectId));
            Assert.Equal(invitations, Invitations());
        }

        [Fact]
        public async Task ConcurrentAssignments_OnlyOneWins()
        {
            var projectId = await SubmittedProjectAsync();
            var invitations = Invitations();
            using var k1 = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);
            using var k2 = fixture.Factory.CreateClientFor(P.CoordinatorA2.UserId);
            var token1 = await k1.GetAntiforgeryTokenAsync("/Project");
            var token2 = await k2.GetAntiforgeryTokenAsync("/Project");

            await Task.WhenAll(
                k1.PostAsync("/Project/AssignCoordinators", new FormUrlEncodedContent(Form(projectId, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId, token1))),
                k2.PostAsync("/Project/AssignCoordinators", new FormUrlEncodedContent(Form(projectId, P.CoordinatorA2.PersonId, P.CoordinatorA1.PersonId, token2))));

            var assigned = await CoordinatorsAsync(projectId);
            Assert.Contains(assigned, new[]
            {
                ((int?)P.CoordinatorA1.PersonId, (int?)P.CoordinatorA2.PersonId),
                ((int?)P.CoordinatorA2.PersonId, (int?)P.CoordinatorA1.PersonId)
            });
            Assert.Equal(invitations + 2, Invitations());
        }

        [Fact]
        public async Task CoordinatorOfOtherTenant_CannotAssign()
        {
            var projectId = await SubmittedProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorB.UserId);

            var response = await AssignAsync(client, projectId, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId);

            Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal((null, null), await CoordinatorsAsync(projectId));
        }
    }
}
