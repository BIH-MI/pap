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

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PAP.Domain.Models.Identity
{
    public class PreviousPassword
    {
        public PreviousPassword() { }

        [Key]
        [Column(Order = 0)]
        public string PasswordHash { get; set; } = default!;

        public DateTimeOffset CreateDate { get; set; }

        [Key]
        [Column(Order = 1)]
        public string UserId { get; set; } = default!;

        public virtual ApplicationUser User { get; set; } = default!;
    }
}