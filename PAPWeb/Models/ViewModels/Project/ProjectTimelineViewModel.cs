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
using PAP.Domain.Models.PAP.User;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Project
{
    public class ProjectTimelineViewModel
    {
        [Display(Name = "Status", ResourceType = typeof(Resources.Resource))]
        public ProjectStatus Status { get; set; }

        [Display(Name = "UserName", ResourceType = typeof(Resources.Resource))]
        public Person Person { get; set; }

        [Display(Name = "CreationDate", ResourceType = typeof(Resources.Resource))]
        public DateTimeOffset CreationDate { get; set; }

        [Display(Name = "Comment", ResourceType = typeof(Resources.Resource))]
        public string Comment { get; set; }
    }
}