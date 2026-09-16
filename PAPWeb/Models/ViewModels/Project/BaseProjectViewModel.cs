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

using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Project
{
    public class BaseProjectViewModel
    {
        public int ID { get; set; }

        [Display(Name = "PublicId", ResourceType = typeof(Resources.Resource))]
        public string PublicID { get; set; } = string.Empty;

        [Display(Name = "ProjectName", ResourceType = typeof(Resources.Resource))]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "PetName", ResourceType = typeof(Resources.Resource))]
        public string PetName { get; set; } = string.Empty;

        [Display(Name = "Tenant", ResourceType = typeof(Resources.Resource))]
        public string Tenant { get; set; } = string.Empty;

        public List<ProjectActionViewModel> Actions { get; set; } = [];
    }
}
