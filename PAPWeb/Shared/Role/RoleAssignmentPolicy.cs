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

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using PAP.Domain.Models.Identity;
using PAP.Web.Shared.Authorization;

namespace PAP.Web.Shared.Role
{
    /// <summary>
    /// Who may assign or remove a role of a user in a tenant (A-01 to A-03, F07, F17):
    /// <list type="bullet">
    /// <item>system administrator: every role in every tenant</item>
    /// <item>tenant administrator (UserRoles.UpdateAll in the tenant): administrative and process roles of the tenant</item>
    /// <item>coordinator (UserRoles.Update in the tenant): process roles of the tenant</item>
    /// </list>
    /// Nobody but a system administrator changes his own roles. The check runs on the server for every role and tenant.
    /// </summary>
    public class RoleAssignmentPolicy(IAuthorizationService authService)
    {
        public async Task<bool> CanAssignAsync(ClaimsPrincipal actor, string targetUserId, ApplicationRole role, string tenantId)
        {
            if (await authService.IsSystemAdminAsync(actor))
                return true;

            if (string.Equals(actor.FindFirstValue(ClaimTypes.NameIdentifier), targetUserId, StringComparison.Ordinal))
                return false;

            return role.AssignmentLevel switch
            {
                RoleAssignmentLevel.Process => await authService.AuthorizePermissionInTenantAsync(actor, tenantId,
                    LegacyPermissions.UpdateUserRoles, LegacyPermissions.UpdateAllUserRoles),
                RoleAssignmentLevel.TenantAdmin => await authService.AuthorizePermissionInTenantAsync(actor, tenantId,
                    LegacyPermissions.UpdateAllUserRoles),
                _ => false
            };
        }
    }
}
