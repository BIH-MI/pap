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
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace PAP.Domain.Models.PAP.User
{
    /// <summary>
    /// default implementation.
    /// </summary>
    public class Person : Person<string>
    {
        /// <summary>
        ///
        /// </summary>
        public Person()
        {
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="Id"></param>
        public Person(string Id) : this()
        {
            PrincipalId = Id;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="email"></param>
        public Person(string Id, string email) : this(Id)
        {
            Email = email;
        }
    }

    public class Person<TKey> : IPerson<TKey>
    {
        public Person()
        {
            Votes = [];
            LastReminder = [];
            CommitteeComments = [];
            UploadedFiles = [];
            PrimaryCoordinatedProjects = [];
            SecondaryCoordinatedProjects = [];
            Projects = [];
            ProjectTimeline = [];
            PersonLabels = [];
        }

        public virtual int ID { get; set; }
        public virtual string? TelephoneNumber { get; set; }
        public virtual string Email { get; set; } = default!;
        public virtual string FirstName { get; set; } = default!;
        public virtual string LastName { get; set; } = default!;
        public AcademicTitle AcademicTitle { get; set; }
        public virtual DateTimeOffset LastUpdated { get; set; }

        public PrincipalType PrincipalType { get; set; } = PrincipalType.User;
        public virtual TKey PrincipalId { get; set; } = default!;

        public virtual ICollection<Project> Projects { get; set; }
        public virtual ICollection<Vote> Votes { get; set; }
        public virtual ICollection<PersonLabel> PersonLabels { get; set; }
        public virtual ICollection<Reminder> LastReminder { get; set; }
        public virtual ICollection<CommitteeComment> CommitteeComments { get; set; }
        public virtual ICollection<Files.PAPFile> UploadedFiles { get; set; }
        public virtual ICollection<Project> PrimaryCoordinatedProjects { get; set; }
        public virtual ICollection<Project> SecondaryCoordinatedProjects { get; set; }
        public virtual ICollection<ProjectTimeline> ProjectTimeline { get; set; }
        public virtual ICollection<PersonList> PersonList { get; set; } = default!;

        [NotMapped]
        public int CommitteeCount
        {
            get
            {
                return Votes.GroupBy(x => x.ProjectID).Select(y => y.Last()).Count();
            }
        }

        [NotMapped]
        public IEnumerable<Project> RequestedProjects
        {
            get
            {
                return Projects;
            }
        }

        [NotMapped]
        public IEnumerable<Project> CoordinatedProjects
        {
            get
            {
                return PrimaryCoordinatedProjects.Union(SecondaryCoordinatedProjects);
            }
        }

        [NotMapped]
        public int OpenCommitteeAnswers
        {
            get
            {
                return Votes.OrderBy(x => x.DateCreated).GroupBy(y => y.ProjectID).Select(z => z.Last()).Count(a => a.Status == VoteStatus.Open);
            }
        }

        [NotMapped]
        public IEnumerable<Project> OpenCommittees
        {
            get
            {
                return Votes.OrderBy(x => x.DateCreated).GroupBy(y => y.ProjectID).Select(z => z.Last()).Where(a => a.Status == VoteStatus.Open).Select(b => b.Project);
            }
        }

        [NotMapped]
        public int VotedCommitteeAnswers
        {
            get
            {
                return Votes.Where(x => x.Project.Status == ProjectStatus.InCommittee).OrderBy(x => x.DateCreated).GroupBy(y => y.ProjectID).Select(z => z.Last()).Count(a => a.Status != VoteStatus.Open);
            }
        }

        [NotMapped]
        public IEnumerable<Project> VotedCommittees
        {
            get
            {
                return Votes.Where(x => x.Project.Status == ProjectStatus.InCommittee).OrderBy(x => x.DateCreated).GroupBy(y => y.ProjectID).Select(z => z.Last()).Where(a => a.Status != VoteStatus.Open).Select(b => b.Project);
            }
        }

        [NotMapped]
        public IEnumerable<Project> Committees
        {
            get
            {
                return Votes.OrderBy(x => x.DateCreated).GroupBy(y => y.ProjectID).Select(z => z.Last().Project);
            }
        }

        [NotMapped]
        public string FullName
        {
            get
            {
                if (AcademicTitle == AcademicTitle.None)
                {
                    return FirstName + " " + LastName;
                }
                else
                {
                    return AcademicTitleString + " " + FirstName + " " + LastName;
                }
            }
        }

        [NotMapped]
        private string AcademicTitleString
        {
            get
            {
                var fi = typeof(AcademicTitle).GetField(AcademicTitle.ToString());

                var attributes = (DescriptionAttribute[]?)fi?.GetCustomAttributes(typeof(DescriptionAttribute), false);

                return attributes?.Length > 0 ? attributes[0].Description : AcademicTitle.ToString();
            }
        }
    }
}