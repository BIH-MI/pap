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
using System.ComponentModel.DataAnnotations;

namespace PAP.Domain.Models.PAP.Request
{
    public enum Category : byte
    {
        [Display(Name = "datacategory_billing", ResourceType = typeof(EnumResource))]
        Billing = 0,
        [Display(Name = "datacategory_imageData", ResourceType = typeof(EnumResource))]
        ImageData,
        [Display(Name = "datacategory_biobank", ResourceType = typeof(EnumResource))]
        Biobank,
        [Display(Name = "datacategory_demographics", ResourceType = typeof(EnumResource))]
        Demographics,
        [Display(Name = "datacategory_diagnoses", ResourceType = typeof(EnumResource))]
        Diagnoses,
        [Display(Name = "datacategory_diagnostics", ResourceType = typeof(EnumResource))]
        Diagnostics,
        [Display(Name = "datacategory_consentStatus", ResourceType = typeof(EnumResource))]
        ConsentStatus,
        [Display(Name = "datacategory_caseData", ResourceType = typeof(EnumResource))]
        CaseData,
        [Display(Name = "datacategory_intensiveCare", ResourceType = typeof(EnumResource))]
        IntensiveCare,
        [Display(Name = "datacategory_clinicalDocumentation", ResourceType = typeof(EnumResource))]
        ClinicalDocumentation,
        [Display(Name = "datacategory_laboratoryFindings", ResourceType = typeof(EnumResource))]
        LaboratoryFindings,
        [Display(Name = "datacategory_medication", ResourceType = typeof(EnumResource))]
        Medication,
        [Display(Name = "datacategory_omics", ResourceType = typeof(EnumResource))]
        Omics,
        [Display(Name = "datacategory_oncology", ResourceType = typeof(EnumResource))]
        Oncology,
        [Display(Name = "datacategory_procedures", ResourceType = typeof(EnumResource))]
        Procedures,
        [Display(Name = "datacategory_structuralData", ResourceType = typeof(EnumResource))]
        StructuralData,
        [Display(Name = "datacategory_studyData", ResourceType = typeof(EnumResource))]
        StudyData,
        [Display(Name = "datacategory_syntheticData", ResourceType = typeof(EnumResource))]
        SyntheticData,
        [Display(Name = "datacategory_microbiology", ResourceType = typeof(EnumResource))]
        Microbiology

        // ,
        // [Display(Name = "datacategory_other", ResourceType = typeof(EnumResource))]
        // Other = byte.MaxValue
    }
}