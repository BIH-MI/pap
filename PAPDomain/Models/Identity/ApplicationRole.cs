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

namespace PAP.Domain.Models.Identity
{
    public class ApplicationRole : IdentityRole<string>
    {
        public virtual string? Description { get; set; }

        /// <summary>
        /// Who may assign this role to users. Maintained by system administrators only.
        /// </summary>
        public RoleAssignmentLevel AssignmentLevel { get; set; } = RoleAssignmentLevel.TenantAdmin;
        public virtual ICollection<ApplicationUserRoleTenant> UserRoleTenants { get; set; }
        public virtual ICollection<ApplicationRoleClaim> RoleClaims { get; set; }
        public virtual ICollection<ServicePrincipalRoleTenant> ServicePrincipalRoleTenants { get; set; }

        public ApplicationRole() : base()
        {
            ServicePrincipalRoleTenants = new HashSet<ServicePrincipalRoleTenant>();
            UserRoleTenants = new HashSet<ApplicationUserRoleTenant>();
            RoleClaims = new HashSet<ApplicationRoleClaim>();
            Id = Guid.NewGuid().ToString();
        }

        public ApplicationRole(string name, string description) : this()
        {
            Name = name;
            Description = description;
        }
    }
}