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
using Microsoft.EntityFrameworkCore;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Claims;

namespace PAP.Web.Shared.Role
{
    /// <summary>
    /// Who may assign or remove a role of a user in a tenant (A-01 to A-03, F07, F17), decision of 23.10.2026 (variant A):
    /// <list type="bullet">
    /// <item>system administrator: every role in every tenant</item>
    /// <item>tenant administrator: process and administrator roles of the tenant</item>
    /// <item>coordinator (Users.AssignRoles in the tenant): process roles of the tenant</item>
    /// </list>
    /// A tenant administrator holds Users.AssignRoles and, in the same tenant, a role of the assignment level
    /// TenantAdmin that itself contains Users.AssignRoles; a misclassified process role without that permission
    /// does not make its holders administrators. Nobody but a system administrator changes his own roles.
    /// The check runs on the server for every role and tenant.
    /// </summary>
    public class RoleAssignmentPolicy(IAuthorizationService authService, IdentityContext identityContext)
    {
        public async Task<bool> CanAssignAsync(ClaimsPrincipal actor, string targetUserId, ApplicationRole role, string tenantId)
        {
            if (await authService.IsSystemAdminAsync(actor))
                return true;

            if (string.Equals(actor.FindFirstValue(ClaimTypes.NameIdentifier), targetUserId, StringComparison.Ordinal))
                return false;

            return role.AssignmentLevel switch
            {
                RoleAssignmentLevel.Process => await CanAssignProcessRolesAsync(actor, tenantId),
                RoleAssignmentLevel.TenantAdmin => await IsTenantAdministratorAsync(actor, tenantId),
                _ => false
            };
        }

        public Task<bool> CanAssignProcessRolesAsync(ClaimsPrincipal actor, string tenantId) =>
            authService.AuthorizePermissionInTenantAsync(actor, tenantId, PAPPermissions.Users.AssignRoles);

        /// <summary>Tenant administrator in the tenant as defined above; system administrators are not included.</summary>
        public async Task<bool> IsTenantAdministratorAsync(ClaimsPrincipal actor, string tenantId)
        {
            var actorId = actor.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(actorId) || !await CanAssignProcessRolesAsync(actor, tenantId))
                return false;

            return await identityContext.UserRoleTenants.AsNoTracking().AnyAsync(urt =>
                urt.UserId == actorId
                && urt.TenantId == tenantId
                && urt.Role.AssignmentLevel == RoleAssignmentLevel.TenantAdmin
                && urt.Role.RoleClaims.Any(c => c.ClaimType == PAPClaimTypes.Permission && c.ClaimValue == PAPPermissions.Users.AssignRoles));
        }
    }
}
