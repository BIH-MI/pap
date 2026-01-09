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

using PAP.Resources;
using PAP.Web.Validators;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Material
{
    public class CreateMaterialFormViewModel
    {
        [Display(Name = "NumCases", ResourceType = typeof(Resource))]

        // [RequiredIf(nameof(NumSamples), BothValid = false, ErrorMessageResourceName = "FieldRequiredIfOtherField", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        [Range(1, 10000)]
        public int? NumCases { get; set; }

        [Display(Name = "NumSamples", ResourceType = typeof(Resource))]

        [RequiredIf(nameof(NumCases), BothValid = true, ErrorMessageResourceName = "FieldRequiredIfOtherField", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        [Range(1, 10000)]
        public int? NumSamples { get; set; }

        [Display(Name = "AliquotAmount", ResourceType = typeof(Resource))]
        [Range(0.00, 1000000.00)]
        public decimal? AliquotAmount { get; set; }

        [Display(Name = "AliquotUnit", ResourceType = typeof(Resource))]
        public int? SelectedAliquotUnitID { get; set; } = 1;
        public Dictionary<string, int> AliquotUnits;

        [Display(Name = "Disease", ResourceType = typeof(Resource))]
        public int? SelectedDiseaseID { get; set; }
        public Dictionary<string, int> Diseases;

        [Display(Name = "Material", ResourceType = typeof(Resource))]
        [Required]
        public int SelectedMaterialID { get; set; }
        public Dictionary<string, int> Materials;

        [Display(Name = "MaterialOther", ResourceType = typeof(Resource))]
        [RequiredIfValue(nameof(SelectedMaterialID), int.MaxValue, ErrorMessageResourceName = "FieldRequiredIfOtherFieldValue", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        public string? MaterialOther { get; set; }

        [Display(Name = "Comment", ResourceType = typeof(Resource))]
        public string? Comment { get; set; }
    }
}