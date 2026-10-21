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
    /// <summary>
    /// Assignment level of a role (who may assign it to a user in a tenant).
    /// </summary>
    public enum RoleAssignmentLevel : byte
    {
        /// <summary>Process roles (coordinator, committee member, requester): coordinators and tenant administrators of the tenant.</summary>
        Process = 1,

        /// <summary>Administrative roles of a tenant: tenant administrators of the tenant and system administrators.</summary>
        TenantAdmin = 2,

        /// <summary>Only system administrators.</summary>
        SystemOnly = 3
    }
}
