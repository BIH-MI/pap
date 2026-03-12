using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Shared.Tenant;
using System.Security.Claims;

namespace PAP.Web.Shared.Claims
{
    public class ServicePrincipalClaimsFactory : IServicePrincipalClaimsFactory
    {
        private readonly IServicePrincipalRoleTenantManager _servicePrincipalRoleTenantManager;

        public ServicePrincipalClaimsFactory(
            IServicePrincipalRoleTenantManager servicePrincipalRoleTenantManager)
        {
            _servicePrincipalRoleTenantManager = servicePrincipalRoleTenantManager;
        }

        public async Task<ClaimsPrincipal> CreateAsync(
            ServicePrincipal servicePrincipal,
            string tenantId,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(servicePrincipal);

            var identity = new ClaimsIdentity(authenticationType: "ServicePrincipal");

            identity.AddClaim(new Claim(PAPClaimTypes.PrincipalId, servicePrincipal.Id));
            identity.AddClaim(new Claim(PAPClaimTypes.PrincipalType, PrincipalType.ServicePrincipal.ToString()));
            identity.AddClaim(new Claim(PAPClaimTypes.TenantKey, tenantId.ToString()));
            identity.AddClaim(new Claim(PAPClaimTypes.ClientId, servicePrincipal.ClientId));

            var claims = await _servicePrincipalRoleTenantManager.GetClaimsAsync(
                servicePrincipal,
                tenantId,
                cancellationToken);

            foreach (var claim in claims)
            {
                if (!identity.HasClaim(c => c.Type == claim.Type && c.Value == claim.Value))
                {
                    identity.AddClaim(claim);
                }
            }

            return new ClaimsPrincipal(identity);
        }
    }
}
