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

                        claims.Add(new Claim(roleClaim.ClaimType, roleClaim.ClaimValue));
                    }
                }
            }

            return [.. claims.Distinct(new ClaimComparer())];
        }
    }
}
