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

using PAP.Domain.Models.PAP.Request;
using PAP.Web.Models.ViewModels.Project;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Committee
{
    public class BaseCommitteeViewModel : BaseProjectViewModel
    {
        [Display(Name = "BeginCommitteeDate", ResourceType = typeof(Resources.Resource))]
        public DateTimeOffset? DateInCommittee { get; set; }

        [Display(Name = "Approval", ResourceType = typeof(Resources.Resource))]
        public bool? Approved { get; set; }

        [Display(Name = "OpenAnswers", ResourceType = typeof(Resources.Resource))]
        public int OpenAnswers { get; set; }

        [Display(Name = "InternalComment", ResourceType = typeof(Resources.Resource))]
        public string CommitteeComment { get; set; }

        public ProjectStatus Status { get; set; }

    }
}
