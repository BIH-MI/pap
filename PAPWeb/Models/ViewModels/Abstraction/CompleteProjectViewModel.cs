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

using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Abstraction
{
    public class CompleteProjectViewModel
    {
        public CompleteProjectViewModel(IStringLocalizer<Resources.Resource> sharedLocalizer)
        {
            // info: Aber auch statisch möglich EnumResource.ResourceManager.GetString(key) ?? source.ToString();
            QuantityTypes = new Dictionary<string, int>
            {
                { sharedLocalizer["Samples"], 0 },
                { sharedLocalizer["Cases"], 1 }
            };
        }

        public int ProjectId { get; set; }

        public IEnumerable<CompleteProjectListViewModel> AddedMaterials;

        [Display(Name = "ProjectName", ResourceType = typeof(Resources.Resource))]
        public string ProjectName { get; set; }

        [Display(Name = "ID", ResourceType = typeof(Resources.Resource))]
        public string ProjectPublicID { get; set; }

        [Display(Name = "Quantity", ResourceType = typeof(Resources.Resource))]
        public int Quantity { get; set; }

        [Display(Name = "Comment", ResourceType = typeof(Resources.Resource))]
        public string Comment { get; set; }

        [Display(Name = "QuantityType", ResourceType = typeof(Resources.Resource))]
        public int SelectedQuantity { get; set; }
        public Dictionary<string, int> QuantityTypes { get; set; }

        [Display(Name = "Disease", ResourceType = typeof(Resources.Resource))]
        public int SelectedDiseaseID { get; set; }
        public Dictionary<string, int> Diseases;

        [Display(Name = "Material", ResourceType = typeof(Resources.Resource))]
        public int SelectedMaterialID { get; set; }
        public Dictionary<string, int> Materials;
    }
}