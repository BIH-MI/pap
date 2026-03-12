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

using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAP.Domain.Models.Identity
{
    public class ServicePrincipalRoleTenant
    {
        public string ServicePrincipalId { get; set; } = default!;
        public string RoleId { get; set; } = default!;
        public string TenantId { get; set; } = default!;

        public virtual ServicePrincipal ServicePrincipal { get; set; } = default!;
        public virtual ApplicationRole Role { get; set; } = default!;
        public virtual ApplicationTenant Tenant { get; set; } = default!;
    }
}
