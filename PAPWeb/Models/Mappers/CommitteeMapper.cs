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

using System.Diagnostics.CodeAnalysis;
using PAP.Domain.Models.PAP.Committee;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Models.ViewModels.Committee;
using Riok.Mapperly.Abstractions;

namespace PAP.Web.Models.Mappers
{
    /// <summary>Committee rounds of a project: overview, votes, comments and reminders.</summary>
    [Mapper]
    public static partial class CommitteeMapper
    {
        // Comments and members

        [MapPropertyFromSource(nameof(CommitteeCommentViewModel.AuthorFullName), Use = nameof(AuthorFullName))]
        public static partial CommitteeCommentViewModel ToCommitteeComment(CommitteeComment comment);

        public static partial CommitteeMemberViewModel ToCommitteeMember(Person person);

        // Projects in the committee

        [MapperIgnoreTarget(nameof(BaseCommitteeViewModel.Actions))]
        [MapProperty(nameof(Project.InternalComment), nameof(BaseCommitteeViewModel.CommitteeComment), Use = nameof(Text))]
        [MapProperty(nameof(Project.PetName), nameof(BaseCommitteeViewModel.PetName), Use = nameof(Text))]
        public static partial BaseCommitteeViewModel ToBaseCommittee(Project project);

        /// <summary>The committee overview; the flags describe the role of the current user in each project.</summary>
        public static IEnumerable<IndexCommitteeViewModel> ToIndexCommittees(IEnumerable<Project> projects, string currentUserEmail)
            => projects.Select(p => ToIndexCommittee(p, currentUserEmail)).ToList();

        public static IndexCommitteeViewModel ToIndexCommittee(Project project, string currentUserEmail)
        {
            var model = MapIndexCommittee(project);
            model.CurrentUserCoordinator = project.Coordinators.Any(m => m.Email.Equals(currentUserEmail));
            model.CurrentUserComittee = project.CommitteeMembers.Any(m => m.Email.Equals(currentUserEmail));
            model.CurrentUserVoted = project.CommitteeMembers.Any(m => m.Email.Equals(currentUserEmail))
                && !project.OpenVotes.Any(v => v.Person.Email.Equals(currentUserEmail));
            // the committee of a project without coordination cannot be opened
            model.IsAccessable = project.Status == ProjectStatus.InCommittee && project.HasCoordinator
                && project.CommitteeMembers.Union(project.Coordinators).Any(m => m.Email.Equals(currentUserEmail));
            return model;
        }

        [IncludeMappingConfiguration(nameof(ToBaseCommittee))]
        [MapperIgnoreTarget(nameof(IndexCommitteeViewModel.DateApproved))]
        [MapperIgnoreTarget(nameof(IndexCommitteeViewModel.CurrentUserCoordinator))]
        [MapperIgnoreTarget(nameof(IndexCommitteeViewModel.CurrentUserComittee))]
        [MapperIgnoreTarget(nameof(IndexCommitteeViewModel.CurrentUserVoted))]
        [MapperIgnoreTarget(nameof(IndexCommitteeViewModel.IsAccessable))]
        [MapPropertyFromSource(nameof(IndexCommitteeViewModel.VotesTotal), Use = nameof(VotesTotal))]
        private static partial IndexCommitteeViewModel MapIndexCommittee(Project project);

        [MapperIgnoreTarget(nameof(CreateCommitteeCommentViewModel.Actions))]
        [MapperIgnoreTarget(nameof(CreateCommitteeCommentViewModel.Text))]
        [MapperIgnoreTarget(nameof(CreateCommitteeCommentViewModel.MentionedUserIds))]
        [MapProperty(nameof(Project.PetName), nameof(CreateCommitteeCommentViewModel.PetName), Use = nameof(Text))]
        public static partial CreateCommitteeCommentViewModel ToCreateCommitteeComment(Project project);

        /// <summary>Details of the committee round. The vote history does not reveal who voted.</summary>
        public static DetailsCommitteeViewModel ToCommitteeDetails(Project project)
        {
            var model = MapCommitteeDetails(project);
            model.VotesCluster = VotesCluster(project);
            model.VotesCluster.ForEach(v => v.Value.ForEach(a => a.MemberPersonId = 0));
            return model;
        }

        [IncludeMappingConfiguration(nameof(ToBaseCommittee))]
        [MapperIgnoreTarget(nameof(DetailsCommitteeViewModel.VotesCluster))]
        [MapperIgnoreTarget(nameof(DetailsCommitteeViewModel.UserVote))]
        [MapperIgnoreTarget(nameof(DetailsCommitteeViewModel.CanComment))]
        [MapperIgnoreTarget(nameof(DetailsCommitteeViewModel.Mentionable))]
        [MapPropertyFromSource(nameof(DetailsCommitteeViewModel.UserComment), Use = nameof(ToCreateCommitteeComment))]
        private static partial DetailsCommitteeViewModel MapCommitteeDetails(Project project);

        [MapperIgnoreTarget(nameof(OpenCommitteeViewModel.Actions))]
        [MapperIgnoreTarget(nameof(OpenCommitteeViewModel.Members))]
        [MapperIgnoreTarget(nameof(OpenCommitteeViewModel.GremiumList))]
        [MapperIgnoreTarget(nameof(OpenCommitteeViewModel.EligibleMemberIds))]
        [MapProperty(nameof(Project.InternalComment), nameof(OpenCommitteeViewModel.Comment), Use = nameof(Text))]
        [MapProperty(nameof(Project.PetName), nameof(OpenCommitteeViewModel.PetName), Use = nameof(Text))]
        [MapPropertyFromSource(nameof(OpenCommitteeViewModel.CommitteeMembers), Use = nameof(LastVoterIds))]
        public static partial OpenCommitteeViewModel ToOpenCommittee(Project project);

        [MapperIgnoreTarget(nameof(CloseCommitteeViewModel.Actions))]
        [MapProperty(nameof(Project.PetName), nameof(CloseCommitteeViewModel.PetName), Use = nameof(Text))]
        [MapProperty(nameof(Project.CommitteeApproved), nameof(CloseCommitteeViewModel.CommitteeApproved), Use = nameof(IsTrue))]
        public static partial CloseCommitteeViewModel ToCloseCommittee(Project project);

        [MapperIgnoreTarget(nameof(ReminderCommitteeViewModel.Actions))]
        [MapProperty(nameof(Project.PetName), nameof(ReminderCommitteeViewModel.PetName), Use = nameof(Text))]
        public static partial ReminderCommitteeViewModel ToReminderCommittee(Project project);

        /// <summary>
        /// The votes of each committee round that still has open votes, keyed by the start of the round (the review
        /// that led to the committee). A round ends with the approval or rejection, or else with the last vote.
        /// </summary>
        public static List<KeyValuePair<DateTimeOffset, List<VoteViewModel>>> VotesCluster(Project project)
        {
            var clusters = new List<KeyValuePair<DateTimeOffset, List<VoteViewModel>>>();

            var timeline = project.Timeline
                .Where(t => t.Status == ProjectStatus.Review
                         || t.Status == ProjectStatus.InCommittee
                         || t.Status == ProjectStatus.Approved
                         || t.Status == ProjectStatus.Rejected)
                .OrderBy(t => t.CreationDate)
                .ToList();

            // all reviews followed by InCommittee
            var reviewPoints = timeline
                .Select((t, i) => new { t, i })
                .Where(x => x.t.Status == ProjectStatus.Review
                         && x.i < timeline.Count - 1
                         && timeline[x.i + 1].Status == ProjectStatus.InCommittee)
                .Select(x => x.t.CreationDate)
                .ToList();

            foreach (var start in reviewPoints)
            {
                var endEvent = timeline.FirstOrDefault(t => t.CreationDate > start
                                                        && (t.Status == ProjectStatus.Approved
                                                            || t.Status == ProjectStatus.Rejected));
                var end = endEvent?.CreationDate ?? project.Votes.Max(v => v.DateCreated);

                var votesInCluster = project.Votes
                    .Where(v => v.DateCreated >= start && v.DateCreated <= end)
                    .OrderBy(v => v.DateCreated)
                    .ToList();

                // only rounds with open votes (no vote date yet)
                if (votesInCluster.Count != 0 && votesInCluster.Any(v => !v.DateVoted.HasValue))
                    clusters.Add(new(start, votesInCluster.Select(ToVote).ToList()));
            }

            return clusters;
        }

        // Votes

        [MapperIgnoreTarget(nameof(VoteViewModel.Actions))]
        [MapperIgnoreTarget(nameof(VoteViewModel.PetName))]
        [MapPropertyFromSource(nameof(VoteViewModel.ID), Use = nameof(ProjectId))]
        [MapPropertyFromSource(nameof(VoteViewModel.Tenant), Use = nameof(ProjectTenant))]
        [MapPropertyFromSource(nameof(VoteViewModel.PublicID), Use = nameof(ProjectPublicId))]
        [MapPropertyFromSource(nameof(VoteViewModel.Name), Use = nameof(ProjectName))]
        [MapPropertyFromSource(nameof(VoteViewModel.CommitteeMember), Use = nameof(MemberName))]
        [MapPropertyFromSource(nameof(VoteViewModel.CommitteeLabel), Use = nameof(SubstituteLabel))]
        [MapProperty(nameof(Vote.PersonID), nameof(VoteViewModel.MemberPersonId))]
        [MapProperty(nameof(Vote.DateVoted), nameof(VoteViewModel.VoteDate))]
        [MapProperty(nameof(Vote.Status), nameof(VoteViewModel.Status), Use = nameof(VoteStatusText))]
        [MapProperty(nameof(Vote.Comment), nameof(VoteViewModel.Comment), Use = nameof(Text))]
        public static partial VoteViewModel ToVote(Vote vote);

        [IncludeMappingConfiguration(nameof(ToVote))]
        [MapPropertyFromSource(nameof(ReminderVoteViewModel.Email), Use = nameof(MemberEmail))]
        [MapPropertyFromSource(nameof(ReminderVoteViewModel.VoterId), Use = nameof(MemberId))]
        [MapPropertyFromSource(nameof(ReminderVoteViewModel.Selected), Use = nameof(IsOpen))]
        [MapPropertyFromSource(nameof(ReminderVoteViewModel.LastReminder), Use = nameof(LastReminder))]
        public static partial ReminderVoteViewModel ToReminderVote(Vote vote);

        /// <summary>The vote form of a committee member; the comment starts empty.</summary>
        [return: NotNullIfNotNull(nameof(vote))]
        public static CreateVoteViewModel? ToCreateVote(Vote? vote)
        {
            if (vote == null)
                return null;
            var model = MapCreateVote(vote);
            // the form shows the status name and starts without vote date and comment
            model.Status = vote.Status.ToString();
            model.VoteDate = null;
            model.Comment = string.Empty;
            return model;
        }

        [IncludeMappingConfiguration(nameof(ToVote))]
        [MapperIgnoreTarget(nameof(CreateVoteViewModel.VoteOptions))]
        [MapProperty(nameof(Vote.PersonID), nameof(CreateVoteViewModel.CommitteePersonId))]
        private static partial CreateVoteViewModel MapCreateVote(Vote vote);

        /// <summary>
        /// The submitted vote. Project and person are only referenced (id, and the project's identifying values);
        /// the status must be the name of a <see cref="VoteStatus"/> value.
        /// </summary>
        public static Vote FromCreateVote(CreateVoteViewModel model) => new()
        {
            PersonID = model.MemberPersonId,
            DateCreated = model.DateCreated ?? default,
            // nothing selected: the default value (Open), as AutoMapper did; the controller reports it
            Status = string.IsNullOrEmpty(model.Status) ? default : Enum.Parse<VoteStatus>(model.Status),
            Comment = model.Comment,
            Project = new Project { ID = model.ID, PublicID = model.PublicID, Name = model.Name, Tenant = model.Tenant },
            Person = new Person(),
        };

        // Helpers. Navigation properties may not be loaded; as before, a missing one yields null or 0.

        [UserMapping(Default = false)]
        private static string Text(string? text) => text!;

        [UserMapping(Default = false)]
        private static bool IsTrue(bool? value) => value ?? false;

        [UserMapping(Default = false)]
        private static string VoteStatusText(VoteStatus status) => EnumText.Of(status);

        private static string AuthorFullName(CommitteeComment comment) => comment.Author?.FullName!;

        private static int VotesTotal(Project project) => project.LastVotes.Count();

        private static int[] LastVoterIds(Project project) => project.LastVotes.Select(v => v.PersonID).ToArray();

        private static int ProjectId(Vote vote) => vote.Project?.ID ?? 0;

        private static string ProjectTenant(Vote vote) => vote.Project?.Tenant!;

        private static string ProjectPublicId(Vote vote) => vote.Project?.PublicID!;

        private static string ProjectName(Vote vote) => vote.Project?.Name!;

        private static string MemberName(Vote vote) => vote.Person?.FullName!;

        private static string MemberEmail(Vote vote) => vote.Person?.Email!;

        private static int MemberId(Vote vote) => vote.Person?.ID ?? 0;

        private static bool IsOpen(Vote vote) => vote.Status == VoteStatus.Open && !vote.DateVoted.HasValue;

        /// <summary>Label of a substitute who votes for a committee member in this project.</summary>
        private static string SubstituteLabel(Vote vote)
            => vote.Person == null ? null!
                : vote.Person.PersonLabels
                    .Where(l => l.LabelType == LabelType.VoteSubstituteLabel && l.ProjectID == vote.ProjectID)
                    .Select(l => l.Label)
                    .FirstOrDefault() ?? string.Empty;

        private static DateTimeOffset? LastReminder(Vote vote)
            => vote.Person?.LastReminder.Where(x => x.Project.ID == vote.ProjectID)
                .OrderByDescending(y => y.DateCreated)
                .Select(x => x.DateCreated)
                .FirstOrDefault();
    }
}
