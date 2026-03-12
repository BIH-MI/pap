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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAP.Domain.Models.Identity
{
    public class ServicePrincipal
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");

        public string ClientId { get; set; } = null!;
        public string DisplayName { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

        public virtual ICollection<ServicePrincipalRoleTenant> ServicePrincipalRoleTenants { get; set; } = [];
    }
}
