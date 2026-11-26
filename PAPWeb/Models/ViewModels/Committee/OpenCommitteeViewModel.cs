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

using PAP.Domain.Models.PAP.User;
using PAP.Web.Models.ViewModels.Project;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Committee
{
    public class OpenCommitteeViewModel : BaseProjectViewModel
    {
        [Display(Name = "InternalCommentInfo", ResourceType = typeof(Resources.Resource))]
        public string Comment { get; set; } = default!;

        [Display(Name = "CommitteeMembers", ResourceType = typeof(Resources.Resource))]
        [Required]
        public int[] CommitteeMembers { get; set; } = [];

        [Display(Name = "CommitteeMember", ResourceType = typeof(Resources.Resource))]

        public IEnumerable<CommitteeMemberViewModel> Members { get; set; } = [];
        [Display(Name = "CommitteeList", ResourceType = typeof(Resources.Resource))]
        public IEnumerable<PersonList> GremiumList { get; set; } = [];

        /// <summary>
        /// Persons who may be assigned as committee members in the project tenant now. Members of a saved list who are
        /// not in it are shown but cannot be selected.
        /// </summary>
        public IReadOnlySet<int> EligibleMemberIds { get; set; } = new HashSet<int>();

        [Display(Name = "VoteDeadline", ResourceType = typeof(Resources.Resource))]
        [DataType(DataType.Text)]
        public DateTimeOffset? VoteDeadline { get; set; }
    }
}