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
    public enum LegalBasis : byte
    {
        [Display(Name = "LegalBasis_Care", ResourceType = typeof(EnumResource))]
        HealthCare = 0,
        [Display(Name = "LegalBasis_InfectionProtectionAct", ResourceType = typeof(EnumResource))]
        InfectionProtectionAct,
        [Display(Name = "LegalBasis_QualityAssurance", ResourceType = typeof(EnumResource))]
        QualityAssurance,
        [Display(Name = "LegalBasis_Research_SpecificConsent", ResourceType = typeof(EnumResource))]
        ResearchSpecificConsent,
        [Display(Name = "LegalBasis_Research_BroadConsent", ResourceType = typeof(EnumResource))]
        ResearchBroadConsent,
        [Display(Name = "LegalBasis_StateHospitalLaw", ResourceType = typeof(EnumResource))]
        StateHospitalLaw,
        [Display(Name = "LegalBasis_HealthDataUtilizationLaw", ResourceType = typeof(EnumResource))]
        HealthDataUtilizationLaw,
        [Display(Name = "LegalBasis_Other", ResourceType = typeof(EnumResource))]
        Other = byte.MaxValue
    }
}