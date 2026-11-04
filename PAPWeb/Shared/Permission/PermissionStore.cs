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
using Microsoft.EntityFrameworkCore;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Web.Shared.Claims;
using PAP.Web.Shared.Common;
using System.Data;

namespace PAP.Web.Shared.Permission
{
    public class PermissionStore(IdentityContext context) : StoreBase<IdentityContext>(context)
    {
        private DbSet<ApplicationRole> Roles => Context.Set<ApplicationRole>();
        private DbSet<ApplicationUser> Users => Context.Set<ApplicationUser>();
        private DbSet<ApplicationUserRoleTenant> UserRoleTenant => Context.Set<ApplicationUserRoleTenant>();
        private DbSet<ApplicationRoleClaim> RoleClaims => Context.Set<ApplicationRoleClaim>();

        public async Task<IdentityResult> AddToPermissionAsync(ApplicationRole role, string permission, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(role);

            if (await HasPermissionAsync(role, permission, cancellationToken))
            {
                return IdentityResult.Failed(new IdentityError { Description = "Permission already in role" });
            }

            await RoleClaims.AddAsync(CreateRolePermission(role, permission), cancellationToken);

            await SaveChangesAsync(cancellationToken);
            return IdentityResult.Success;
        }

        public async Task<IdentityResult> RemoveFromPermissionAsync(ApplicationRole role, string permission, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(role);

            var rolePermission = await FindRoleClaimPermissionAsync(role, permission, cancellationToken);
            if (rolePermission is null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "Permission not in role" });
            }

            RoleClaims.Remove(rolePermission);

            await SaveChangesAsync(cancellationToken);

            return IdentityResult.Success;
        }

        public async Task<IList<string>> GetUserPermissionsAsync(ApplicationUser user, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(user);

            var claimedUser = await Users.FindAsync([user.Id], cancellationToken: cancellationToken);
            _ = claimedUser ?? throw new ArgumentNullException(nameof(user));

            var t = UserRoleTenant.Include(u => u.Role).Where(u => u.UserId == claimedUser.Id).SelectMany(s => s.Role.RoleClaims);
            var result = t.Where(p => p.ClaimType == PAPClaimTypes.Permission).Select(s => s.ClaimValue);

            return await result.ToListAsync(cancellationToken: cancellationToken);
        }

        public async Task<IList<ApplicationUser>> GetUsersForPermission(string permission, string tenantId = null)
        {
            ArgumentNullException.ThrowIfNull(permission);

            var userRoleTenant = UserRoleTenant
                .Include(urt => urt.User)
                .Include(urt => urt.Role)

                .Where(u => u.Role.RoleClaims.Any(rc => rc.ClaimType == PAPClaimTypes.Permission && rc.ClaimValue == permission));

            if (!string.IsNullOrEmpty(tenantId))
            {
                userRoleTenant = userRoleTenant.Where(urt => urt.TenantId == tenantId);
            }

            var users = await userRoleTenant
                .Select(urt => urt.User)
                .Distinct()
                .ToListAsync();

            return users;
        }

        /// <summary>
        /// Approved, not permanently locked users that hold all permissions in the tenant, through any of their roles
        /// there. Two queries, used for eligibility (<see cref="Authorization.EligibilityProfiles"/>).
        /// </summary>
        public async Task<IList<ApplicationUser>> GetUsersWithAllPermissionsAsync(IReadOnlyCollection<string> permissions, string tenantId)
        {
            ArgumentNullException.ThrowIfNull(permissions);
            ArgumentException.ThrowIfNullOrEmpty(tenantId);
            var required = permissions.Distinct().ToList();

            // pairs of user and required permission in the tenant; small per tenant, grouped in memory
            var grants = await UserRoleTenant
                .Where(urt => urt.TenantId == tenantId)
                .SelectMany(urt => urt.Role.RoleClaims
                    .Where(rc => rc.ClaimType == PAPClaimTypes.Permission && required.Contains(rc.ClaimValue!))
                    .Select(rc => new { urt.UserId, rc.ClaimValue }))
                .ToListAsync();
            var userIds = grants
                .GroupBy(g => g.UserId)
                .Where(g => g.Select(x => x.ClaimValue).Distinct().Count() == required.Count)
                .Select(g => g.Key)
                .ToList();

            // IsLockedOutPermanent is computed from the lockout fields and filtered after loading
            var users = await Users.Where(u => userIds.Contains(u.Id) && u.IsApproved).ToListAsync();
            return [.. users.Where(u => !u.IsLockedOutPermanent)];
        }

        public async Task<bool> UserHasPermissionAsync(string userId, string permission, string tenantId = null)
        {
            ArgumentNullException.ThrowIfNullOrEmpty(userId);
            ArgumentNullException.ThrowIfNullOrEmpty(permission);

            var user = await Users.FindAsync([userId]);
            ArgumentNullException.ThrowIfNull(user);

            var userRoleTenant = user.UserRoleTenants
                .Where(u => u.Role.RoleClaims.Any(rc => rc.ClaimType == PAPClaimTypes.Permission && rc.ClaimValue == permission));

            if (!string.IsNullOrEmpty(tenantId))
            {
                userRoleTenant = userRoleTenant.Where(urt => urt.TenantId == tenantId);
            }

            return userRoleTenant.Any();
        }

        public async Task<IList<string>> GetPermissionsAsync(ApplicationRole role, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(role);

            var query = from rolepermissions in RoleClaims
                        where rolepermissions.RoleId == role.Id
                        && rolepermissions.ClaimType == PAPClaimTypes.Permission
                        select rolepermissions.ClaimValue;

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<IList<ApplicationRoleClaim>> GetRoleClaimPermissionsAsync(ApplicationRole role, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(role);

            var query = from rolepermissions in RoleClaims
                        where rolepermissions.RoleId == role.Id
                        && rolepermissions.ClaimType == PAPClaimTypes.Permission
                        select rolepermissions;

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<bool> HasPermissionAsync(ApplicationRole role, string permission, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(role);

            var rolePermission = await FindRolePermissionAsync(role, permission, cancellationToken);

            return rolePermission is not null;
        }

        public ApplicationRole? GetRole(string normalizedRole, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Roles?.SingleOrDefault(role => role.NormalizedName == normalizedRole);
        }

        public ApplicationUser? GetUser(string userId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Users?.SingleOrDefault(user => user.Id.Equals(userId));
        }

        public async Task<string?> FindRolePermissionAsync(ApplicationRole role, string permission, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var per = await GetPermissionsAsync(role, cancellationToken);
            return await Task.FromResult(per.FirstOrDefault(p => p.Equals(permission)));
        }

        public async Task<ApplicationRoleClaim?> FindRoleClaimPermissionAsync(ApplicationRole role, string permission, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var per = await GetRoleClaimPermissionsAsync(role, cancellationToken);
            return await Task.FromResult(per.FirstOrDefault(p => p.ClaimValue == permission));
        }

        private static ApplicationRoleClaim CreateRolePermission(ApplicationRole role, string permission)
        {
            return new ApplicationRoleClaim
            {
                RoleId = role.Id,
                ClaimType = PAPClaimTypes.Permission,
                ClaimValue = permission
            };
        }
    }
}