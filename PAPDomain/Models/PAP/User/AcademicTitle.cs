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

namespace PAP.Domain.Models.PAP.User
{
    public enum AcademicTitle : byte
    {
        [Description("")]
        [Display(Name = "AcademicTitle_None", ResourceType = typeof(EnumResource))]
        None = 0,
        [Description("Prof.")]
        [Display(Name = "AcademicTitle_Prof", ResourceType = typeof(EnumResource))]
        Prof,
        [Description("Prof. Dr.")]
        [Display(Name = "AcademicTitle_ProfDr", ResourceType = typeof(EnumResource))]
        ProfDr,
        [Description("Ph.D.")]
        [Display(Name = "AcademicTitle_PhD", ResourceType = typeof(EnumResource))]
        PhD,
        [Description("Dr.")]
        [Display(Name = "AcademicTitle_Dr", ResourceType = typeof(EnumResource))]
        Dr
    }
}