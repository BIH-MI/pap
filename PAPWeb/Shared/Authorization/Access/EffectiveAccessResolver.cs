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
using Microsoft.Extensions.Caching.Memory;
using PAP.Domain.DAL;
using PAP.Web.Shared.Claims;

namespace PAP.Web.Shared.Authorization.Access
{
    /// <summary>Effective access of a user, resolved from the database (variant A, F16).</summary>
    public sealed record EffectiveAccess(
        bool IsApproved,
        bool IsLockedOutPermanent,
        bool IsSystemAdmin,
        string? SecurityStamp,
        IReadOnlyList<string> Tenants,
        IReadOnlyList<string> TenantPermissions);

    /// <summary>
    /// Resolves tenants and permissions of a user per request. Results are cached in memory and invalidated by
    /// <see cref="AccessCacheInvalidator"/> on every relevant identity change; the expiry is only a safety net.
    /// </summary>
    public class EffectiveAccessResolver(IdentityContext identityContext, IMemoryCache cache, AccessCacheInvalidator invalidator)
    {
        private static readonly TimeSpan SafetyNet = TimeSpan.FromMinutes(5);

        public async Task<EffectiveAccess?> GetAsync(string userId, CancellationToken cancellationToken = default)
        {
            // read the generations before the query, so a change during the query cannot leave a stale entry
            var key = $"access:{invalidator.GlobalGeneration}:{invalidator.UserGeneration(userId)}:{userId}";
            if (cache.TryGetValue(key, out EffectiveAccess? cached))
                return cached;

            var access = await LoadAsync(userId, cancellationToken);
            cache.Set(key, access, SafetyNet);
            return access;
        }

        private async Task<EffectiveAccess?> LoadAsync(string userId, CancellationToken cancellationToken)
        {
            var user = await identityContext.Users
                .IgnoreQueryFilters()
                .AsNoTracking()
                // one user with few roles: a single query is cheaper than split queries and stays consistent
                .AsSingleQuery()
                .Where(u => u.Id == userId)
                .Select(u => new
                {
                    u.IsApproved,
                    u.LockoutEnd,
                    u.IsSystemAdmin,
                    u.SecurityStamp,
                    Roles = u.UserRoleTenants.Select(urt => new
                    {
                        urt.TenantId,
                        Permissions = urt.Role.RoleClaims
                            .Where(c => c.ClaimType == PAPClaimTypes.Permission)
                            .Select(c => c.ClaimValue)
                    })
                })
                .SingleOrDefaultAsync(cancellationToken);

            if (user is null)
                return null;

            return new EffectiveAccess(
                user.IsApproved,
                user.LockoutEnd == DateTimeOffset.MaxValue,
                user.IsSystemAdmin,
                user.SecurityStamp,
                [.. user.Roles.Select(r => r.TenantId).Distinct()],
                [.. user.Roles.SelectMany(r => r.Permissions.Where(p => p != null).Select(p => $"{r.TenantId}:{p}")).Distinct()]);
        }
    }
}
