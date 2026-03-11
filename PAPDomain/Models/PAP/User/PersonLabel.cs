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

namespace PAP.Domain.Models.PAP.User
{
    public class PersonLabel
    {
        public int Id { get; set; }

        public int? ProjectID { get; set; }

        public int PersonID { get; set; }

        public string Label { get; set; } = string.Empty;

        public LabelType LabelType { get; set; }

        public virtual Project Project { get; set; } = default!;

        public virtual Person Person { get; set; } = default!;
    }
}