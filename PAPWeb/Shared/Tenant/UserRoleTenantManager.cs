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
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Common;
using System.Security.Claims;

namespace PAP.Web.Shared.Tenant
{
    public class UserRoleTenantManager(IServiceScopeFactory scopeFactory,
        RoleManager<ApplicationRole> roleManager,
        TenantManager tenantManager
        ) : ManagerBase<IdentityContext, UserRoleTenantStore>(scopeFactory), IUserRoleTenantManager
    {
        public async Task<IdentityResult> AssignRoleToUserInTenantAsync(string userId, string roleName, string tenantId, CancellationToken cancellationToken = default)
        {
            var user = await Store.GetUserByIdAsync(userId, cancellationToken);
            if (user == null) return IdentityResult.Failed(new IdentityError { Description = "User not found." });

            return await AssignRoleToUserInTenantAsync(user, roleName, tenantId, cancellationToken);
        }

        public async Task<IdentityResult> AssignRoleToUserInTenantAsync(ApplicationUser user, string roleName, string tenantId, CancellationToken cancellationToken = default)
        {
            if (user == null) return IdentityResult.Failed(new IdentityError { Description = "User not found." });

            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null) return IdentityResult.Failed(new IdentityError { Description = "Role not found." });

            var tenant = await tenantManager.GetByIdAsync(tenantId);
            if (tenant == null) return IdentityResult.Failed(new IdentityError { Description = "Tenant not found." });

            if (!await Store.ExistsAsync(user.Id, role.Id, tenant.Id, cancellationToken))
            {
                await Store.AddAsync(new ApplicationUserRoleTenant
                {
                    UserId = user.Id,
                    RoleId = role.Id,
                    TenantId = tenant.Id
                }, cancellationToken);
            }

            return IdentityResult.Success;
        }

        public async Task<IdentityResult> AssignRoleByIdToUserInTenantAsync(string userId, string roleId, string tenantId, CancellationToken cancellationToken = default)
        {
            var role = await roleManager.FindByIdAsync(roleId);
            if (role == null) return IdentityResult.Failed(new IdentityError { Description = "Role not found." });

            return await AssignRoleToUserInTenantAsync(userId, role.Name!, tenantId, cancellationToken);
        }

        public async Task<IdentityResult> RemoveRoleFromUserInTenantAsync(string userId, string roleName, string tenantId, CancellationToken cancellationToken = default)
        {
            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null) return IdentityResult.Failed(new IdentityError { Description = "Role not found." });

            var entity = await Store.FindAsync(userId, role.Id, tenantId, cancellationToken);
            if (entity == null) return IdentityResult.Failed(new IdentityError { Description = "Role assignment not found." });

            await Store.DeleteAsync(entity, cancellationToken);
            return IdentityResult.Success;
        }

        public async Task<IdentityResult> RemoveUserFromTenantAsync(string userId, string tenantId, CancellationToken cancellationToken = default)
        {
            var tenant = await tenantManager.GetByIdAsync(tenantId);
            if (tenant == null) return IdentityResult.Failed(new IdentityError { Description = "Tenant not found." });

            await Store.RemoveUserFromTenantAsync(userId, tenantId, cancellationToken);
            return IdentityResult.Success;
        }

        public async Task<List<ApplicationTenant>> GetTenantsForUserAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await Store.GetTenantsForUserAsync(userId, cancellationToken);
        }

        public async Task<List<ApplicationRole>> GetRolesForUserInTenantAsync(string userId, string tenantId, CancellationToken cancellationToken = default)
        {
            return await Store.GetRolesForUserInTenantAsync(userId, tenantId, cancellationToken);
        }

        public async Task<List<ApplicationUser>> GetUsersInRoleForTenantAsync(string roleName, string tenantId, CancellationToken cancellationToken = default)
        {
            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null) return [];

            return await Store.GetUsersInRoleForTenantAsync(role.Id, tenantId, cancellationToken);
        }

        public Task<IList<Claim>> GetClaimsAsync(ApplicationUser user, string? tenantId = null, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(user);
            return Store.GetClaimsAsync(user.Id, tenantId, cancellationToken);
        }

        public async Task<bool> IsUserInRoleInTenantAsync(string userId, string roleName, string tenantId, CancellationToken cancellationToken = default)
        {
            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null) return false;

            return await Store.ExistsAsync(userId, role.Id, tenantId, cancellationToken);
        }

        public async Task<IList<string>> GetRolesAsync(ApplicationUser user, string? tenantId = null, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(user);
            var roles = await Store.GetRolesAsync(user, tenantId, cancellationToken);

            return roles;
        }

        public async Task<IList<string>> GetTenantsForUserPermissionAsync(ApplicationUser user, CancellationToken cancellationToken = default, params string[] permissions)
        {
            ArgumentNullException.ThrowIfNull(user);
            var tenants = await Store.GetTenantsForUserPermissionAsync(user, cancellationToken, permissions);

            return tenants;
        }
    }
}