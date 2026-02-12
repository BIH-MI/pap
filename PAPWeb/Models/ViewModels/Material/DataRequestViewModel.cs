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
using PAP.Resources;
using PAP.Web.Validators;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Models.ViewModels.Material
{
    public class DataRequestViewModel : BaseRequestViewModel
    {
        [Display(Name = "hpc_description", ResourceType = typeof(Resource))]
        public bool HpcRequired { get; set; }

        [Display(Name = "dataCategories", ResourceType = typeof(Resource))]
        public IEnumerable<Category> DataCategory { get; set; } = new List<Category>();

        [Display(Name = "DataDescription", ResourceType = typeof(Resource))]
        [Required]
        public string DataDescription { get; set; }

        [Display(Name = "CTONo", ResourceType = typeof(Resource))]
        [RequiredIfValue(nameof(DataProtection), (int)Domain.Models.PAP.Request.DataProtection.PositiveVote, ErrorMessageResourceName = "FieldRequiredIfOtherFieldValue", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        [RequiredIfValue(nameof(DataProtection), (int)Domain.Models.PAP.Request.DataProtection.InVote, ErrorMessageResourceName = "FieldRequiredIfOtherFieldValue", ErrorMessageResourceType = typeof(ValidationErrorMessageResource))]
        public string? CTONo { get; set; }

        [Display(Name = "DataProtection", ResourceType = typeof(Resource))]
        public DataProtection? DataProtection { get; set; }

        [Display(Name = "Pseudonymization", ResourceType = typeof(Resource))]
        public Pseudonymization? Pseudonymization { get; set; }

        public int ProjectId { get; set; }
    }
}