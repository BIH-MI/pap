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

using PAP.Domain.Models.PAP.Committee;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;

namespace PAP.Web.Test.Shared.Projects
{
    /// <summary>Which votes belong to the current voting round of a project.</summary>
    public class VotingRoundTests
    {
        private static readonly DateTimeOffset T0 = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        private static DateTimeOffset At(int day) => T0.AddDays(day);

        private static readonly Person Alice = new("alice", "alice@example.test") { ID = 1 };
        private static readonly Person Bob = new("bob", "bob@example.test") { ID = 2 };

        private static Project WithTimeline(params (ProjectStatus Status, int Day)[] entries)
        {
            var project = new Project();
            var id = 1;
            foreach (var (status, day) in entries)
                project.Timeline.Add(new ProjectTimeline { ID = id++, Status = status, CreationDate = At(day) });
            return project;
        }

        private static void Vote(Project project, Person person, int created, int? voted = null) =>
            project.Votes.Add(new Vote
            {
                Person = person, PersonID = person.ID, DateCreated = At(created),
                DateVoted = voted is null ? null : At(voted.Value),
                Status = voted is null ? VoteStatus.Open : VoteStatus.Approved
            });

        [Fact]
        public void FirstRound_VotesOfTheRound()
        {
            var project = WithTimeline((ProjectStatus.Draft, 0), (ProjectStatus.Review, 1), (ProjectStatus.InCommittee, 3));
            Vote(project, Alice, 2);
            Vote(project, Bob, 2, voted: 4);

            Assert.Equal([1, 2], project.LastVotes.Select(v => v.PersonID).Order());
            Assert.Single(project.OpenVotes);
            Assert.False(project.CurrentRoundWithoutVotes);
        }

        [Fact]
        public void SecondRoundAfterCorrection_WithoutNewAssignment_NeedsVotes()
        {
            var project = WithTimeline((ProjectStatus.Draft, 0), (ProjectStatus.Review, 1), (ProjectStatus.InCommittee, 3),
                (ProjectStatus.Draft, 5), (ProjectStatus.Review, 6), (ProjectStatus.InCommittee, 8));
            Vote(project, Alice, 2, voted: 4);
            Vote(project, Bob, 2, voted: 4);

            // the committee of the first round is still the current committee
            Assert.True(project.CurrentRoundWithoutVotes);
            Assert.Equal([1, 2], project.LastVotes.Select(v => v.PersonID).Order());
            Assert.Empty(project.OpenVotes);
        }

        [Fact]
        public void SecondRoundAfterCorrection_WithVotesOfTheRound_AreOpen()
        {
            var project = WithTimeline((ProjectStatus.Draft, 0), (ProjectStatus.Review, 1), (ProjectStatus.InCommittee, 3),
                (ProjectStatus.Draft, 5), (ProjectStatus.Review, 6), (ProjectStatus.InCommittee, 8));
            Vote(project, Alice, 2, voted: 4);
            Vote(project, Bob, 2, voted: 4);
            Vote(project, Alice, 8);
            Vote(project, Bob, 8);

            Assert.False(project.CurrentRoundWithoutVotes);
            Assert.Equal(2, project.OpenVotes.Count());
            Assert.Equal(2, project.OpenAnswers);
        }

        [Fact]
        public void FollowUpRequest_AfterReopening_RoundStartsWithTheNewReview()
        {
            var project = WithTimeline((ProjectStatus.Draft, 0), (ProjectStatus.Review, 1), (ProjectStatus.InCommittee, 3),
                (ProjectStatus.Approved, 5), (ProjectStatus.Completed, 6), (ProjectStatus.Draft, 7),
                (ProjectStatus.Review, 8), (ProjectStatus.InCommittee, 10));
            Vote(project, Alice, 2, voted: 4);
            Vote(project, Bob, 2, voted: 4);
            Vote(project, Bob, 9);

            Assert.Equal([2], project.LastVotes.Select(v => v.PersonID));
            Assert.Single(project.OpenVotes);
        }
    }
}
