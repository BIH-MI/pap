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
    public class CloseCommitteeViewModel : BaseProjectViewModel
    {
        [Display(Name = "CreationDate", ResourceType = typeof(Resources.Resource))]
        public DateTimeOffset? DateInCommittee { get; set; }

        [Display(Name = "Votes", ResourceType = typeof(Resources.Resource))]
        public List<VoteViewModel> LastVotes { get; set; }

        [Display(Name = "Approval", ResourceType = typeof(Resources.Resource))]
        public bool CommitteeApproved { get; set; }
    }
}