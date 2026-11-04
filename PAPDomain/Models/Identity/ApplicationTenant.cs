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

namespace PAP.Domain.Models.Identity
{
    public class ApplicationTenant
    {
        public const string TENANT_BIOBANK = "Biobank";
        public const string TENANT_DIZ = "DIZ";
        public const string TENANT_BIODIZ = "BiobankDIZ";
        public const int DescriptionMaxLength = 500;

        public ApplicationTenant()
        {
            UserRoleTenants = new HashSet<ApplicationUserRoleTenant>();
            ServicePrincipalRoleTenants = new HashSet<ServicePrincipalRoleTenant>();
        }

        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;

        /// <summary>What the tenant is used for; maintained by the system administrator.</summary>
        public string? Description { get; set; }

        public virtual ICollection<ApplicationUserRoleTenant> UserRoleTenants { get; private set; }
        public virtual ICollection<ServicePrincipalRoleTenant> ServicePrincipalRoleTenants { get; private set; }
    }
}