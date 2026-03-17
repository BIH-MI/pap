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

using Microsoft.EntityFrameworkCore;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Web.Shared.Claims;
using PAP.Web.Shared.Common;
using System.Security.Claims;

namespace PAP.Web.Shared.Tenant
{
    public class UserRoleTenantStore(IdentityContext identityContext) : StoreBase<IdentityContext>(identityContext), IUserRoleTenantStore
    {
        public async Task<ApplicationUserRoleTenant?> FindAsync(string userId, string roleId, string tenantId, CancellationToken cancellationToken = default)
        {
            return await Context.UserRoleTenants
                .FirstOrDefaultAsync(x =>
                    x.UserId == userId &&
                    x.RoleId == roleId &&
                    x.TenantId == tenantId,
                    cancellationToken);
        }

        public async Task<bool> ExistsAsync(string userId, string roleId, string tenantId, CancellationToken cancellationToken = default)
        {
            return await Context.UserRoleTenants
                .AnyAsync(x => x.UserId == userId && x.RoleId == roleId && x.TenantId == tenantId, cancellationToken);
        }

        public async Task AddAsync(ApplicationUserRoleTenant entry, CancellationToken cancellationToken = default)
        {
            Context.UserRoleTenants.Add(entry);
            await Context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(ApplicationUserRoleTenant entity, CancellationToken cancellationToken = default)
        {
            Context.UserRoleTenants.Remove(entity);
            await Context.SaveChangesAsync(cancellationToken);
        }

        public async Task RemoveUserFromTenantAsync(string userId, string tenantId, CancellationToken cancellationToken = default)
        {
            var entries = await Context.UserRoleTenants
                .Where(x => x.UserId == userId && x.TenantId == tenantId)
                .ToListAsync(cancellationToken);

            Context.UserRoleTenants.RemoveRange(entries);
            await Context.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<ApplicationTenant>> GetTenantsForUserAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await Context.UserRoleTenants
                .Where(x => x.UserId == userId)
                .Select(x => x.Tenant)
                .Distinct()
                .ToListAsync(cancellationToken);
        }

        public async Task<List<ApplicationRole>> GetRolesForUserInTenantAsync(string userId, string tenantId, CancellationToken cancellationToken = default)
        {
            return await Context.UserRoleTenants
                .Where(x => x.UserId == userId && x.TenantId == tenantId)
                .Select(x => x.Role)
                .ToListAsync(cancellationToken);
        }

        public async Task<IList<Claim>> GetClaimsAsync(string userId, string? tenantId = null, CancellationToken cancellationToken = default)
        {
            var query = Context.UserRoleTenants
                .Include(urt => urt.Role)
                    .ThenInclude(r => r.RoleClaims)
                .Where(urt => urt.UserId == userId);

            if (!string.IsNullOrEmpty(tenantId))
            {
                query = query.Where(urt => urt.TenantId == tenantId);
            }

            var entries = await query.ToListAsync(cancellationToken);

            var claims = new List<Claim>();

            foreach (var urt in entries)
            {
                var tid = urt.TenantId;

                foreach (var rc in urt.Role.RoleClaims)
                {
                    if (rc.ClaimType == PAPClaimTypes.Permission)
                    {
                        // format: permission = "tenantId:permission"
                        claims.Add(new Claim(PAPClaimTypes.Permission, $"{tid}:{rc.ClaimValue}"));
                    }
                    else
                    {
                        claims.Add(new Claim(rc.ClaimType!, rc.ClaimValue!));
                    }
                }
            }

            // remove duplicates
            return [.. claims.DistinctBy(c => new { c.Type, c.Value })];
        }

        public async Task<List<ApplicationUser>> GetUsersInRoleForTenantAsync(string roleId, string tenantId, CancellationToken cancellationToken = default)
        {
            return await Context.UserRoleTenants
                .Where(x => x.RoleId == roleId && x.TenantId == tenantId)
                .Select(x => x.User)
                .Distinct()
                .ToListAsync(cancellationToken);
        }

        public async Task<ApplicationUser?> GetUserByIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await Context.Users.FindAsync([userId, cancellationToken], cancellationToken);
        }

        public async Task<IList<string>> GetRolesAsync(ApplicationUser user, string? tenantId = null, CancellationToken cancellationToken = default)
        {
            var query = Context.UserRoleTenants
                .Include(urt => urt.Role)
                .Where(urt => urt.UserId == user.Id);

            if (!string.IsNullOrEmpty(tenantId))
                query = query.Where(urt => urt.TenantId == tenantId);

            var roles = await query
                .Select(urt => urt.Role.Name)
                .Where(name => name != null)
                .Distinct()
                .ToListAsync(cancellationToken);

            return [.. roles.Cast<string>()];
        }

        public async Task<IList<string>> GetTenantsForUserPermissionAsync(ApplicationUser user, CancellationToken cancellationToken = default, params string[] permissions)
        {
            ArgumentNullException.ThrowIfNull(user);

            if (permissions.Length == 0)
            {
                return [];
            }

            var query = Context.UserRoleTenants
                .Include(urt => urt.Role)
                    .ThenInclude(r => r.RoleClaims)
                .Where(urt => urt.UserId == user.Id && urt.Role.RoleClaims.Any(rc => permissions.Any(p => rc.ClaimValue!.EndsWith(p))));
            var entries = await query.ToListAsync(cancellationToken);
            var tenantIds = entries
                .Select(urt => urt.TenantId)
                .Distinct()
                .ToList();
            return [.. tenantIds];
        }
    }
}