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

namespace PAP.Web.Models.ViewModels.Material
{
    public class MaterialRequestViewModel : BaseRequestViewModel
    {
        [Display(Name = "Disease", ResourceType = typeof(Resources.Resource))]
        public string? DiseaseName { get; set; }

        public string DiseaseDescription { get; set; }

        [Display(Name = "Material", ResourceType = typeof(Resources.Resource))]
        public string MaterialName { get; set; }

        [Display(Name = "MaterialOther", ResourceType = typeof(Resources.Resource))]
        public string MaterialOther { get; set; }

        public string MaterialDescription { get; set; }

        [Display(Name = "NumCases", ResourceType = typeof(Resources.Resource))]
        public int? NumCases { get; set; }

        [Display(Name = "NumSamples", ResourceType = typeof(Resources.Resource))]
        public int? NumSamples { get; set; }

        [Display(Name = "AliquotAmount", ResourceType = typeof(Resources.Resource))]
        public decimal? AliquotAmount { get; set; }

        [Display(Name = "AliquotUnit", ResourceType = typeof(Resources.Resource))]
        public string? AliquotUnitName { get; set; }
    }
}