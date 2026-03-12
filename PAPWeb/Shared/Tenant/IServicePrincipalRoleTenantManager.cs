using PAP.Domain.Models.Identity;
using System.Security.Claims;

namespace PAP.Web.Shared.Tenant
{
    public interface IServicePrincipalRoleTenantManager
    {
        Task<IList<Claim>> GetClaimsAsync(
        ServicePrincipal servicePrincipal,
        string? tenantId,
        CancellationToken cancellationToken = default);
    }
}
