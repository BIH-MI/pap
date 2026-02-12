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

using Microsoft.EntityFrameworkCore;

namespace PAP.Domain.Models.PAP.Request
{
    [PrimaryKey(nameof(ProjectId), nameof(MetaDate))]
    public abstract class ProjectMeta<T> where T : struct, Enum
    {
        public int ProjectId { get; set; }
        public virtual Project Project { get; set; } = default!;
        public T MetaDate { get; set; }
    }
}