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
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PAP.Domain.Models.PAP.Request
{
    [TypeConverter(typeof(EnumConverter))]
    public enum ProjectStatus : byte
    {
        Unknown = 0,

        // Entwurf
        [Display(Name = "ProjectStatus_Draft", ResourceType = typeof(EnumResource))]
        Draft,

        // Prüfung
        [Display(Name = "ProjectStatus_Review", ResourceType = typeof(EnumResource))]
        Review,

        // Abstimmung
        [Display(Name = "ProjectStatus_InCommittee", ResourceType = typeof(EnumResource))]
        InCommittee,

        // Abgelehnt
        [Display(Name = "ProjectStatus_Rejected", ResourceType = typeof(EnumResource))]
        Rejected,

        // Genehmigt
        [Display(Name = "ProjectStatus_Approved", ResourceType = typeof(EnumResource))]
        Approved,

        // Fertiggestellt
        [Display(Name = "ProjectStatus_Completed", ResourceType = typeof(EnumResource))]
        Completed,

        // Geschlossen
        [Display(Name = "ProjectStatus_Closed", ResourceType = typeof(EnumResource))]
        Closed,

        // Befragt
        [Display(Name = "ProjectStatus_Surveyed", ResourceType = typeof(EnumResource))]
        Surveyed
    }
}