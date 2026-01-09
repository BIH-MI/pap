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

using PAP.Domain.Models.Identity;
using PAP.Resources;
using System.ComponentModel.DataAnnotations;

namespace PAP.Domain.Models.PAP.Request
{
    public enum ProjectKind : byte
    {
        [ForTenant(ApplicationTenant.TENANT_DIZ)]
        [ForTenant(ApplicationTenant.TENANT_BIOBANK)]
        [ForTenant(ApplicationTenant.TENANT_BIODIZ)]
        [Display(Name = "ProjectType_audit", ResourceType = typeof(EnumResource))]
        Audit = 0,
        [ForTenant(ApplicationTenant.TENANT_DIZ)]
        [ForTenant(ApplicationTenant.TENANT_BIOBANK)]
        [ForTenant(ApplicationTenant.TENANT_BIODIZ)]
        [Display(Name = "ProjectType_qm", ResourceType = typeof(EnumResource))]
        QualityManagement,
        [ForTenant(ApplicationTenant.TENANT_DIZ)]
        [ForTenant(ApplicationTenant.TENANT_BIODIZ)]
        [Display(Name = "ProjectType_cdss", ResourceType = typeof(EnumResource))]
        Cdss,
        [ForTenant(ApplicationTenant.TENANT_DIZ)]
        [ForTenant(ApplicationTenant.TENANT_BIODIZ)]
        [Display(Name = "ProjectType_infra", ResourceType = typeof(EnumResource))]
        Infrastructure,
        [ForTenant(ApplicationTenant.TENANT_DIZ)]
        [ForTenant(ApplicationTenant.TENANT_BIOBANK)]
        [ForTenant(ApplicationTenant.TENANT_BIODIZ)]
        [Display(Name = "ProjectType_feasablestudy", ResourceType = typeof(EnumResource))]
        FeasableStudy,
        [ForTenant(ApplicationTenant.TENANT_DIZ)]
        [ForTenant(ApplicationTenant.TENANT_BIODIZ)]
        [Display(Name = "ProjectType_service", ResourceType = typeof(EnumResource))]
        Service,

        // Research
        [ForTenant(ApplicationTenant.TENANT_DIZ)]
        [ForTenant(ApplicationTenant.TENANT_BIOBANK)]
        [ForTenant(ApplicationTenant.TENANT_BIODIZ)]
        [Display(Name = "ProjectType_Research_Internal", ResourceType = typeof(EnumResource))]
        ResearchInternal,
        [ForTenant(ApplicationTenant.TENANT_DIZ)]
        [ForTenant(ApplicationTenant.TENANT_BIOBANK)]
        [ForTenant(ApplicationTenant.TENANT_BIODIZ)]
        [Display(Name = "ProjectType_Research_External", ResourceType = typeof(EnumResource))]
        ResearchExternal,
        [ForTenant(ApplicationTenant.TENANT_DIZ)]
        [ForTenant(ApplicationTenant.TENANT_BIOBANK)]
        [ForTenant(ApplicationTenant.TENANT_BIODIZ)]
        [Display(Name = "ProjectType_Research_JointResearch", ResourceType = typeof(EnumResource))]
        ResearchJointResearch,
        [ForTenant(ApplicationTenant.TENANT_DIZ)]
        [ForTenant(ApplicationTenant.TENANT_BIOBANK)]
        [ForTenant(ApplicationTenant.TENANT_BIODIZ)]
        [Display(Name = "ProjectType_Research_ContractResearch", ResourceType = typeof(EnumResource))]
        ContractResearch,
        [ForTenant(ApplicationTenant.TENANT_DIZ)]
        [ForTenant(ApplicationTenant.TENANT_BIOBANK)]
        [ForTenant(ApplicationTenant.TENANT_BIODIZ)]
        [Display(Name = "ProjectType_other", ResourceType = typeof(EnumResource))]
        Other = byte.MaxValue
    }
}