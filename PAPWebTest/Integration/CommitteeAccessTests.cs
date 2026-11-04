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
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Committee;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Shared.Authorization;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// S5 (R-05 to R-07): votes, representation, comments, mentions, committee lists and substitute labels.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class CommitteeAccessTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        /// <summary>InCommittee project in tenant A with K1/K2 and the committee member G.</summary>
        private Task<int> CommitteeProjectAsync() =>
            PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Committee {Guid.NewGuid():N}", P.TenantA, P.Requester.PersonId,
                ProjectStatus.InCommittee, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId, [P.CommitteeMemberA.PersonId]);

        private async Task<List<Vote>> VotesAsync(int projectId, int personId)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;
            return await pap.Votes.AsNoTracking().Where(v => v.ProjectID == projectId && v.PersonID == personId).ToListAsync();
        }

        private static Task<HttpResponseMessage> VoteAsync(HttpClient client, int projectId, int committeePersonId) =>
            client.PostFormAsync($"/Committee/Vote/{projectId}", "/Project",
            [
                new("ID", projectId.ToString()),
                new("CommitteePersonId", committeePersonId.ToString()),
                new("Status", nameof(VoteStatus.Approved)),
                new("Comment", "ok")
            ]);

        private static Task<HttpResponseMessage> CommentAsync(HttpClient client, int projectId, params int[] mentioned) =>
            client.PostFormAsync($"/Committee/Comment/{projectId}", "/Project",
            [
                new("ID", projectId.ToString()),
                new("Text", "comment"),
                new("MentionedUserIds", $"[{string.Join(',', mentioned)}]")
            ]);

        private static async Task<HttpResponseMessage> PostJsonAsync(HttpClient client, string url, object body)
        {
            var token = await client.GetAntiforgeryTokenAsync("/Project");
            using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(body) };
            request.Headers.Add(HttpTestExtensions.AntiforgeryHeader, token);
            return await client.SendAsync(request);
        }

        // ---- votes ---------------------------------------------------------------------------

        [Fact]
        public async Task CommitteeMember_CastsOwnVote()
        {
            var projectId = await CommitteeProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.CommitteeMemberA.UserId);

            Assert.Equal(HttpStatusCode.Redirect, (await VoteAsync(client, projectId, P.CommitteeMemberA.PersonId)).StatusCode);
            Assert.Contains(await VotesAsync(projectId, P.CommitteeMemberA.PersonId), v => v.Status == VoteStatus.Approved);
        }

        [Fact]
        public async Task CommitteeMember_CannotVoteAsAnotherPerson()
        {
            var projectId = await CommitteeProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.CommitteeMemberA.UserId);

            Assert.Equal(HttpStatusCode.Forbidden, (await VoteAsync(client, projectId, P.UninvolvedA.PersonId)).StatusCode);
            Assert.Empty(await VotesAsync(projectId, P.UninvolvedA.PersonId));
        }

        [Fact]
        public async Task AssignedCoordinator_VotesOnBehalfOfCommitteeMember()
        {
            var projectId = await CommitteeProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            Assert.Equal(HttpStatusCode.Redirect, (await VoteAsync(client, projectId, P.CommitteeMemberA.PersonId)).StatusCode);
            Assert.Contains(await VotesAsync(projectId, P.CommitteeMemberA.PersonId), v => v.Status == VoteStatus.Approved);
        }

        [Fact]
        public async Task AssignedCoordinator_CannotVoteForPersonOutsideTheCommittee()
        {
            var projectId = await CommitteeProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            Assert.Equal(HttpStatusCode.Forbidden, (await VoteAsync(client, projectId, P.UninvolvedA.PersonId)).StatusCode);
            Assert.Empty(await VotesAsync(projectId, P.UninvolvedA.PersonId));
        }

        [Fact]
        public async Task SecondaryVoteForm_OnlyForCommitteeMembersOfTheProject()
        {
            var projectId = await CommitteeProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var member = await client.GetAsync($"/Committee/SecondaryVoteForm?id={projectId}&personId={P.CommitteeMemberA.PersonId}");
            var outsider = await client.GetAsync($"/Committee/SecondaryVoteForm?id={projectId}&personId={P.UninvolvedA.PersonId}");

            Assert.Equal(HttpStatusCode.OK, member.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, outsider.StatusCode);
        }

        // ---- comments and mentions -----------------------------------------------------------

        [Fact]
        public async Task UninvolvedUserWithVotePermission_CannotComment()
        {
            var projectId = await CommitteeProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.UninvolvedA.UserId);

            Assert.Equal(HttpStatusCode.Forbidden, (await CommentAsync(client, projectId)).StatusCode);
        }

        [Fact]
        public async Task Mention_OfPersonOutsideTheProject_IsRejectedWithoutMail()
        {
            var projectId = await CommitteeProjectAsync();
            using var client = fixture.Factory.CreateClientFor(P.CommitteeMemberA.UserId);

            var response = await CommentAsync(client, projectId, P.UninvolvedA.PersonId);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Empty(fixture.Factory.Emails.SentTo(P.UninvolvedA.Email));
        }

        [Fact]
        public async Task Mention_OfCoordinatorOfTheProject_SendsMail()
        {
            var projectId = await CommitteeProjectAsync();
            var before = fixture.Factory.Emails.SentTo(P.CoordinatorA2.Email).Count;
            using var client = fixture.Factory.CreateClientFor(P.CommitteeMemberA.UserId);

            Assert.Equal(HttpStatusCode.OK, (await CommentAsync(client, projectId, P.CoordinatorA2.PersonId)).StatusCode);
            Assert.True(fixture.Factory.Emails.SentTo(P.CoordinatorA2.Email).Count > before);
        }

        [Fact]
        public async Task CoordinatorWhoIsAlsoCommitteeMember_DoesNotBreakTheDiscussion()
        {
            var projectId = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Committee {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, ProjectStatus.InCommittee, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId,
                [P.CommitteeMemberA.PersonId, P.CoordinatorA2.PersonId]);
            using var client = fixture.Factory.CreateClientFor(P.CommitteeMemberA.UserId);

            Assert.Equal(HttpStatusCode.OK, (await CommentAsync(client, projectId)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await CommentAsync(client, projectId, P.CoordinatorA2.PersonId)).StatusCode);
        }

        [Fact]
        public async Task FormerCommitteeMemberWithCoordinatorRole_NeitherCommentsNorGetsMentions()
        {
            // the committee role was replaced by the coordinator role; the project still lists him as committee member
            var former = await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"former-g-{Guid.NewGuid():N}@pap.test",
                (PersonaSeeder.RoleCoordinator, P.TenantA));
            var projectId = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Committee {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, ProjectStatus.InCommittee, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId,
                [P.CommitteeMemberA.PersonId, former.PersonId]);
            using var formerClient = fixture.Factory.CreateClientFor(former.UserId);
            using var memberClient = fixture.Factory.CreateClientFor(P.CommitteeMemberA.UserId);

            Assert.Equal(HttpStatusCode.Forbidden, (await CommentAsync(formerClient, projectId)).StatusCode);

            // the current committee member still writes; the mention of the former member sends no mail
            Assert.Equal(HttpStatusCode.OK, (await CommentAsync(memberClient, projectId, former.PersonId)).StatusCode);
            Assert.Empty(fixture.Factory.Emails.SentTo(former.Email));
        }

        [Fact]
        public async Task CommentForm_ForAssignedCoordinatorAndCommitteeMember_NotForOtherCoordinatorOfTheTenant()
        {
            var projectId = await CommitteeProjectAsync();
            var other = await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"other-k-{Guid.NewGuid():N}@pap.test",
                (PersonaSeeder.RoleCoordinator, P.TenantA));
            using var coordinator = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);
            using var member = fixture.Factory.CreateClientFor(P.CommitteeMemberA.UserId);
            using var otherCoordinator = fixture.Factory.CreateClientFor(other.UserId);

            const string form = "id=\"MentionedUserIds\"";
            Assert.Contains(form, await coordinator.GetStringAsync($"/Committee/Details/{projectId}"));
            Assert.Contains(form, await member.GetStringAsync($"/Committee/Details/{projectId}"));
            // the other coordinator reads the discussion, but does not take part in it
            var otherPage = await otherCoordinator.GetStringAsync($"/Committee/Details/{projectId}");
            Assert.Contains("id=\"chatList\"", otherPage);
            Assert.DoesNotContain(form, otherPage);
        }

        [Fact]
        public async Task MentionList_HoldsCurrentParticipantsWithoutTitle_NotFormerCommitteeMembers()
        {
            var former = await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"former-g-{Guid.NewGuid():N}@pap.test",
                (PersonaSeeder.RoleCoordinator, P.TenantA));
            var professor = await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"prof-g-{Guid.NewGuid():N}@pap.test",
                (PersonaSeeder.RoleVoter, P.TenantA));
            using (var scope = fixture.Factory.Services.CreateScope())
            {
                var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
                pap.DisableTenantFilter = true;
                var person = await pap.Persons.SingleAsync(p => p.ID == professor.PersonId);
                person.AcademicTitle = AcademicTitle.Prof;
                await pap.SaveChangesAsync();
            }
            var projectId = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Committee {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, ProjectStatus.InCommittee, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId,
                [professor.PersonId, former.PersonId]);
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var page = await client.GetStringAsync($"/Committee/Details/{projectId}");

            // the academic title is not part of the mentioned name
            Assert.Matches($"\\{{\"PersonId\":{professor.PersonId},\"Name\":\"(?!Prof)[^\"]+\"}}", page);
            Assert.Contains($"{{\"PersonId\":{P.CoordinatorA2.PersonId},", page);
            Assert.DoesNotContain($"{{\"PersonId\":{former.PersonId},", page);
            Assert.DoesNotContain($"{{\"PersonId\":{P.CoordinatorA1.PersonId},", page);
        }

        // ---- committee lists -----------------------------------------------------------------

        [Fact]
        public async Task CommitteeList_ForOtherTenant_IsRejected()
        {
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var response = await PostJsonAsync(client, "/Committee/CreateCommitteeList",
                new { ListName = $"B {Guid.NewGuid():N}", MemberIds = new[] { P.CommitteeMemberA.PersonId }, TenantId = P.TenantB });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task CommitteeList_WithMemberNotEligibleInTenant_IsRejected()
        {
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var response = await PostJsonAsync(client, "/Committee/CreateCommitteeList",
                new { ListName = $"A {Guid.NewGuid():N}", MemberIds = new[] { P.Requester.PersonId }, TenantId = P.TenantA });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CommitteeList_OfTenantA_CanBeChangedByAnyCoordinatorOfA_ButNotByCoordinatorOfB()
        {
            using var k1 = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);
            var created = await PostJsonAsync(k1, "/Committee/CreateCommitteeList",
                new { ListName = $"A {Guid.NewGuid():N}", MemberIds = new[] { P.CommitteeMemberA.PersonId }, TenantId = P.TenantA });
            Assert.Equal(HttpStatusCode.OK, created.StatusCode);
            var listId = (await created.Content.ReadFromJsonAsync<CreatedList>())!.ListId;

            using var kb = fixture.Factory.CreateClientFor(P.CoordinatorB.UserId);
            var editB = await PostJsonAsync(kb, "/Committee/EditCommitteeList", new { ListId = listId, ListName = "x", MemberIds = new[] { P.CommitteeMemberA.PersonId } });
            var deleteB = await kb.PostFormAsync($"/Committee/DeleteCommitteeList/{listId}", "/Project", []);
            Assert.Equal(HttpStatusCode.Forbidden, editB.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deleteB.StatusCode);

            using var k2 = fixture.Factory.CreateClientFor(P.CoordinatorA2.UserId);
            var editA = await PostJsonAsync(k2, "/Committee/EditCommitteeList", new { ListId = listId, ListName = "renamed", MemberIds = new[] { P.CommitteeMemberA.PersonId } });
            Assert.Equal(HttpStatusCode.OK, editA.StatusCode);
        }

        private record CreatedList(bool Success, int ListId);

        // ---- catalog v2 (P1-3c) -------------------------------------------------------------

        [Fact]
        public async Task CommitteeMemberOfTheTenant_CannotOpenForeignCommittee()
        {
            // before P1-3c any holder of Votes.View in the tenant could open every committee
            var projectId = await CommitteeProjectAsync();
            using var uninvolved = fixture.Factory.CreateClientFor(P.UninvolvedA.UserId);
            using var member = fixture.Factory.CreateClientFor(P.CommitteeMemberA.UserId);

            Assert.Equal(HttpStatusCode.Redirect, (await uninvolved.GetAsync($"/Committee/Details/{projectId}")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await member.GetAsync($"/Committee/Details/{projectId}")).StatusCode);
        }

        [Fact]
        public async Task LegacyCoordinatorPermissions_NoLongerManageSubstitutes()
        {
            var legacy = await PersonaSeeder.CreateTestUserWithPermissionsAsync(fixture.Factory.Services, P.TenantA,
                LegacyPermissions.ViewProjects, LegacyPermissions.UpdateAllProjects, LegacyPermissions.ViewAllVotes, LegacyPermissions.AssignActors);
            var projectId = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Committee {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, ProjectStatus.InCommittee, legacy.PersonId, P.CoordinatorA2.PersonId, [P.CommitteeMemberA.PersonId]);
            using var client = fixture.Factory.CreateClientFor(legacy.UserId);

            var response = await client.PostFormAsync("/Committee/CreateSubstituteLabel", "/Project",
            [
                new("personId", P.UninvolvedA.PersonId.ToString()),
                new("substituteId", P.CommitteeMemberA.PersonId.ToString()),
                new("projectId", projectId.ToString())
            ]);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task InternalComment_IsSavedOnlyWithItsPermission()
        {
            var assigner = await PersonaSeeder.CreateTestUserWithPermissionsAsync(fixture.Factory.Services, P.TenantA,
                PAPPermissions.Projects.View, PAPPermissions.Committee.AssignMembers);
            var withoutPermission = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Review {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, ProjectStatus.Review, assigner.PersonId, P.CoordinatorA2.PersonId);
            var withPermission = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Review {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, ProjectStatus.Review, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId);

            async Task AssignAsync(string userId, int projectId)
            {
                using var client = fixture.Factory.CreateClientFor(userId);
                await client.PostFormAsync($"/Committee/Assign/{projectId}", $"/Committee/Assign/{projectId}",
                [
                    new("ID", projectId.ToString()),
                    new("CommitteeMembers", P.CommitteeMemberA.PersonId.ToString()),
                    new("Comment", "internal note")
                ]);
            }
            async Task<string?> CommentOfAsync(int projectId)
            {
                using var scope = fixture.Factory.Services.CreateScope();
                var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
                pap.DisableTenantFilter = true;
                return (await pap.Projects.AsNoTracking().SingleAsync(p => p.ID == projectId)).InternalComment;
            }

            await AssignAsync(assigner.UserId, withoutPermission);
            await AssignAsync(P.CoordinatorA1.UserId, withPermission);

            Assert.Null(await CommentOfAsync(withoutPermission));
            Assert.Equal("internal note", await CommentOfAsync(withPermission));
        }

        // ---- substitute labels ---------------------------------------------------------------

        [Fact]
        public async Task SubstituteLabel_RequiresAssignedCoordinatorOfTheProject()
        {
            var projectId = await CommitteeProjectAsync();
            var fields = new KeyValuePair<string, string>[]
            {
                new("personId", P.UninvolvedA.PersonId.ToString()),
                new("substituteId", P.CommitteeMemberA.PersonId.ToString()),
                new("projectId", projectId.ToString())
            };

            // coordinator permission only in tenant B, member of tenant A
            using var mixed = fixture.Factory.CreateClientFor(P.RequesterACoordinatorB.UserId);
            Assert.Equal(HttpStatusCode.Forbidden, (await mixed.PostFormAsync("/Committee/CreateSubstituteLabel", "/Project", fields)).StatusCode);

            using var k1 = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);
            Assert.Equal(HttpStatusCode.OK, (await k1.PostFormAsync("/Committee/CreateSubstituteLabel", "/Project", fields)).StatusCode);
        }

        [Fact]
        public async Task SubstituteLabel_ForPersonOutsideTheCommittee_IsRejected()
        {
            var projectId = await CommitteeProjectAsync();
            using var k1 = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var response = await k1.PostFormAsync("/Committee/CreateSubstituteLabel", "/Project",
            [
                new("personId", P.CommitteeMemberA.PersonId.ToString()),
                new("substituteId", P.UninvolvedA.PersonId.ToString()),
                new("projectId", projectId.ToString())
            ]);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }
}
