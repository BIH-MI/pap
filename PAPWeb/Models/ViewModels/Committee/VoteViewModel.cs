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

using PAP.Web.Models.ViewModels.Project;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Committee
{
    public class VoteViewModel : BaseProjectViewModel
    {
        [Display(Name = "CommitteeMember", ResourceType = typeof(Resources.Resource))]
        public string CommitteeMember { get; set; } = default!;

        public int MemberPersonId { get; set; }

        public string CommitteeLabel { get; set; } = default!;

        [Display(Name = "Status", ResourceType = typeof(Resources.Resource))]
        public string Status { get; set; } = default!;

        [Display(Name = "Comment", ResourceType = typeof(Resources.Resource))]
        public string Comment { get; set; } = default!;

        [Display(Name = "VoteDate", ResourceType = typeof(Resources.Resource))]
        public DateTimeOffset? VoteDate { get; set; }

        public DateTimeOffset? DateCreated { get; set; }
    }
}