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
    public enum Scope : byte
    {
        [Display(Name = "scope_local", ResourceType = typeof(EnumResource))]
        Local = 0,
        [Display(Name = "scope_regional", ResourceType = typeof(EnumResource))]
        Regional,
        [Display(Name = "scope_national", ResourceType = typeof(EnumResource))]
        National,
        [Display(Name = "scope_eu", ResourceType = typeof(EnumResource))]
        EU,
        [Display(Name = "scope_international", ResourceType = typeof(EnumResource))]
        International,
        [Display(Name = "scope_other", ResourceType = typeof(EnumResource))]
        Other = byte.MaxValue
    }
}