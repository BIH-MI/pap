using PAP.Domain.Models.Identity;
using System.Security.Claims;

namespace PAP.Web.Shared.Claims
{
    public interface IServicePrincipalClaimsFactory
    {
        Task<ClaimsPrincipal> CreateAsync(
        ServicePrincipal servicePrincipal,
        string tenantId,
        CancellationToken cancellationToken = default);
    }
}
