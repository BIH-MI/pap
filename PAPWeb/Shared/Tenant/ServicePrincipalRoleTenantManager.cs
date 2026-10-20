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
using System.Security.Claims;

namespace PAP.Web.Shared.Tenant
{
    public class ServicePrincipalRoleTenantManager : IServicePrincipalRoleTenantManager
    {
        private readonly IdentityContext _identityContext;

        public ServicePrincipalRoleTenantManager(IdentityContext identityContext)
        {
            _identityContext = identityContext;
        }

        public async Task<IList<Claim>> GetClaimsAsync(
            ServicePrincipal servicePrincipal,
            string? tenantId,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(servicePrincipal);

            IQueryable<ServicePrincipalRoleTenant> query = _identityContext.ServicePrincipalRoleTenants
                .AsNoTracking()
                .Where(x => x.ServicePrincipalId == servicePrincipal.Id)
                .Include(x => x.Role)
                .ThenInclude(r => r.RoleClaims);

            if (tenantId is not null)
            {
                query = query.Where(x => x.TenantId == tenantId);
            }

            var roleTenants = await query.ToListAsync(cancellationToken);

            var claims = new List<Claim>();

            foreach (var roleTenant in roleTenants)
            {
                // Tenant claim
                claims.Add(new Claim(PAPClaimTypes.TenantKey, roleTenant.TenantId.ToString()));

                // Role claim
                if (!string.IsNullOrWhiteSpace(roleTenant.Role?.Name))
                {
                    claims.Add(new Claim(ClaimTypes.Role, roleTenant.Role.Name));
                }

                // RoleClaims -> Permissions / weitere Claims
                if (roleTenant.Role?.RoleClaims is not null)
                {
                    foreach (var roleClaim in roleTenant.Role.RoleClaims)
                    {
                        if (string.IsNullOrWhiteSpace(roleClaim.ClaimType) ||
                            string.IsNullOrWhiteSpace(roleClaim.ClaimValue))
                        {
                            continue;
                        }

                        // permissions are bound to the tenant of the role assignment, same format as for users
                        var value = roleClaim.ClaimType == PAPClaimTypes.Permission
                            ? $"{roleTenant.TenantId}:{roleClaim.ClaimValue}"
                            : roleClaim.ClaimValue;

                        claims.Add(new Claim(roleClaim.ClaimType, value));
                    }
                }
            }

            return [.. claims.Distinct(new ClaimComparer())];
        }
    }
}
