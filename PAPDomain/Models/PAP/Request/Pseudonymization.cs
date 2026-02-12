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
    public enum Pseudonymization : byte
    {
        [Display(Name = "Pseudonymization_NoPseudonyms", ResourceType = typeof(EnumResource))]
        NoPseudonyms = 0,
        [Display(Name = "Pseudonymization_PseudonymsDefined", ResourceType = typeof(EnumResource))]
        PseudonymsDefined,
        [Display(Name = "Pseudonymization_PseudonymsCreate", ResourceType = typeof(EnumResource))]
        PSeudonymsCreate,
        [Display(Name = "Pseudonymization_AnonymousData", ResourceType = typeof(EnumResource))]
        AnonymousData,
        [Display(Name = "Pseudonymization_SyntheticData", ResourceType = typeof(EnumResource))]
        SyntheticData
    }
}