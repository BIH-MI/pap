using PAP.Domain.Models.PAP.User;
using System.Security.Claims;

namespace PAP.Web.Shared.Claims
{
    public interface ICurrentPrincipalAccessor
    {
        ClaimsPrincipal Principal { get; }

        string? PrincipalId { get; }
        PrincipalType? PrincipalType { get; }

        string? TenantId { get; }

        bool IsAuthenticated { get; }
    }
}
