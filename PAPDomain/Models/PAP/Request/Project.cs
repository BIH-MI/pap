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
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.User;
using System.ComponentModel.DataAnnotations.Schema;

namespace PAP.Domain.Models.PAP.Request
{
    public class Project
    {
        public int ID { get; set; }
        public string PublicID { get; set; } = default!;
        public string? StudyCode { get; set; }
        public string Name { get; set; } = default!;
        public string? PetName { get; set; } = default!;
        public string? CentrumOther { get; set; }
        public int? CentrumId { get; set; } // Optional foreign key property
        public virtual Centrum? Centrum { get; set; } = null!;
        public string? FinanciationOther { get; set; }
        public string? LegalBasisOther { get; set; }
        public string? ProjectKindOther { get; set; }
        public string? ScopeOther { get; set; }
        public bool ContributingInstitution { get; set; } = default;
        public string? Superior { get; set; }
        public string? SuperiorEmail { get; set; }
        public bool RequesterIsPI { get; set; } = default;
        public string? ResearchPartner { get; set; }
        public string? ConsentDetails { get; set; }
        public string? Position { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset DateCreated { get; set; }
        public bool EthicsCommitteeLater { get; set; }
        public ProjectStatus Status { get; set; }
        public string Tenant { get; set; } = default!;
        public string? InternalComment { get; set; }
        public DateTimeOffset? VoteDeadline { get; set; }

        /// <summary>
        /// Most recent timeline entry. The database returns the timeline unordered, so the order is
        /// always taken from the creation date (ties by ID).
        /// </summary>
        [NotMapped]
        public ProjectTimeline? LatestTimelineEntry => Timeline
            .OrderByDescending(x => x.CreationDate).ThenByDescending(x => x.ID).FirstOrDefault();

        [NotMapped]
        public DateTimeOffset? DateInCommittee => Timeline
            .Where(x => x.Status == ProjectStatus.InCommittee)
            .Select(x => (DateTimeOffset?)x.CreationDate).Max();

        [NotMapped]
        public bool? Approved => Status switch
        {
            ProjectStatus.Review => null,
            ProjectStatus.InCommittee => null,
            ProjectStatus.Rejected => false,
            ProjectStatus.Approved => true,
            ProjectStatus.Completed => true,
            ProjectStatus.Closed => true,
            ProjectStatus.Surveyed => true,
            ProjectStatus.Unknown => null,
            ProjectStatus.Draft => null,
            _ => false,
        };

        [NotMapped]
        public bool Assigned => PrimaryCoordinator != null && SecondaryCoordinator != null;

        /// <summary>Submitted at least once; a draft returned for correction remains submitted.</summary>
        [NotMapped]
        public bool WasSubmitted => Status != ProjectStatus.Draft || Timeline.Any(t => t.Status == ProjectStatus.Review);

        /// <summary>The assigned coordinators; empty while none is assigned.</summary>
        [NotMapped]
        public IEnumerable<Person> Coordinators => new[] { PrimaryCoordinator, SecondaryCoordinator }.OfType<Person>();

        [NotMapped]
        public bool HasCoordinator => PrimaryCoordinator is not null || SecondaryCoordinator is not null;

        [NotMapped]
        public IEnumerable<MaterialRequest> OpenMaterialRequests => MaterialRequests.Where(x => x.Status == RequestStatus.Requested);

        [NotMapped]
        public IEnumerable<DataRequest> OpenDataRequests => DataRequests.Where(x => x.Status == RequestStatus.Requested);

        [NotMapped]
        public IEnumerable<Vote> LastVotes => GetLastVotes();

        [NotMapped]
        public IEnumerable<Vote> OpenVotes => GetOpenVotes();

        [NotMapped]
        public bool? CommitteeApproved => Votes.OrderBy(x => x.DateCreated).GroupBy(y => y.PersonID).Select(z => z.Last()).All(a => a.Status == VoteStatus.Approved || a.Status == VoteStatus.WithReservations);

        [NotMapped]
        public int OpenAnswers => GetOpenVotes().Count();

        [NotMapped]
        public IEnumerable<PAPFile> Messages => Files.Where(x => x.FileType == FileType.ProjectAttachment);

        [NotMapped]
        public IEnumerable<PAPFile> DescriptionFiles => Files.Where(x => x.FileType == FileType.ProjectDescription);

        [NotMapped]
        public IEnumerable<PAPFile> EthicsFiles => Files.Where(x => x.FileType == FileType.EthicsCommittee);

        /// <summary>Proposal PDF of the FDPG import (one file at most).</summary>
        [NotMapped]
        public PAPFile? ProposalPdfFile => Files.FirstOrDefault(x => x.FileType == FileType.ProposalPdf);

        /// <summary>Feasibility query of the FDPG import (one file at most).</summary>
        [NotMapped]
        public PAPFile? FeasibilityQueryFile => Files.FirstOrDefault(x => x.FileType == FileType.FeasibilityQuery);

        /// <summary>Data set description (Excel) of the FDPG import (one file at most).</summary>
        [NotMapped]
        public PAPFile? DataRequestDescriptionFile => Files.FirstOrDefault(x => x.FileType == FileType.DataRequestDescription);

        /// <summary>The typed files of the FDPG import; they are shown separately and cannot be deleted.</summary>
        [NotMapped]
        public IEnumerable<PAPFile> ImportedFiles => Files.Where(x => IsImportedFileType(x.FileType));

        public static bool IsImportedFileType(FileType type) =>
            type is FileType.ProposalPdf or FileType.FeasibilityQuery or FileType.DataRequestDescription;

        [NotMapped]
        public IEnumerable<Person> CommitteeMembers => GetCurrentCommitteeMembers();

        public virtual ICollection<DataRequest> DataRequests { get; set; }
        public virtual ICollection<MaterialRequest> MaterialRequests { get; set; }
        public virtual ICollection<MaterialListRequest> MaterialListRequests { get; set; }
        public virtual ICollection<Vote> Votes { get; set; }
        public virtual ICollection<PersonLabel> PersonLabels { get; set; }
        public virtual ICollection<Reminder> LastReminder { get; set; }
        public virtual ICollection<PAPFile> Files { get; set; }
        public virtual ICollection<ProjectTimeline> Timeline { get; set; }
        public virtual ICollection<CommitteeComment> CommitteeComments { get; set; }
        public virtual ICollection<ProjectLegalBasis> LegalBasis { get; set; }
        public virtual ICollection<ProjectFinanciation> Financiation { get; set; }
        public virtual ICollection<ProjectScope> Scope { get; set; }
        public virtual ICollection<PProjectKind> ProjectKind { get; set; }

        public virtual Person Requester { get; set; } = default!;

        [InverseProperty("PrimaryCoordinatedProjects")]
        public virtual Person? PrimaryCoordinator { get; set; }
        [InverseProperty("SecondaryCoordinatedProjects")]
        public virtual Person? SecondaryCoordinator { get; set; }

        public Project()
        {
            MaterialRequests = [];
            MaterialListRequests = [];
            DataRequests = [];

            Votes = [];
            LastReminder = [];
            Files = [];
            Timeline = [];
            CommitteeComments = [];

            LegalBasis = [];
            Financiation = [];
            Scope = [];
            ProjectKind = [];
            PersonLabels = [];
        }

        private IEnumerable<Person> GetCurrentCommitteeMembers()
        {
            if (!LastVotes.Any())
                return [];

            var lastVote = LastVotes.Select(v => v.DateCreated).DefaultIfEmpty().Max();

            var lastApproved = Timeline
                .Where(t => t.Status == ProjectStatus.Approved)
                .Select(t => t.CreationDate)
                .DefaultIfEmpty(DateTimeOffset.MinValue)
                .Max();

            return lastVote > lastApproved
                ? LastVotes.Select(v => v.Person)
                : [];
        }

        private IEnumerable<Vote> GetOpenVotes()
        {
            return LastVotes.Where(v => v.Status == VoteStatus.Open);
        }

        /// <summary>
        /// A later voting round (after a correction or a follow-up request) that has no votes of its own yet: nobody was
        /// assigned for it, so the committee of the previous round has to vote again.
        /// </summary>
        [NotMapped]
        public bool CurrentRoundWithoutVotes
        {
            get
            {
                var starts = VotingRoundStarts();
                return starts.Count > 1 && !Votes.Any(v => v.DateCreated >= starts[0]);
            }
        }

        /// <summary>
        /// Start of every voting round, the latest first: the review that was directly followed by the committee.
        /// </summary>
        private List<DateTimeOffset> VotingRoundStarts()
        {
            var ordered = Timeline.OrderBy(t => t.CreationDate).ThenBy(t => t.ID).ToList();
            return ordered
                .Zip(ordered.Skip(1), (current, next) => new { current, next })
                .Where(x => x.current.Status == ProjectStatus.Review && x.next.Status == ProjectStatus.InCommittee)
                .Select(x => x.current.CreationDate)
                .Reverse()
                .ToList();
        }

        private IEnumerable<Vote> GetLastVotes()
        {
            var starts = VotingRoundStarts();
            var start = starts.FirstOrDefault();

            // if there are no voters for the next voting round in case of correction requested before
            if (starts.Count > 1 && !Votes.Any(v => v.DateCreated >= start && !v.DateVoted.HasValue))
            {
                start = starts[1];
            }

            var lastVotes = Votes
                .Where(v => v.DateCreated >= start)     // only votes from the start
                .OrderBy(v => v.DateCreated)            // ensure that they are sorted chronologically
                .GroupBy(v => v.Person.ID)              // group by person
                .Select(g => g.Last())                  // take the last vote per person
                ;

            return lastVotes;
        }
    }
}
