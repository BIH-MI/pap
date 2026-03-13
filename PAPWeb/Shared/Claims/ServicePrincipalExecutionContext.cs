using System.Security.Claims;

namespace PAP.Web.Shared.Claims
{
    public class ServicePrincipalExecutionContext
    {
        public required ClaimsPrincipal Principal { get; init; }
        public required string TenantId { get; init; }
    }
}
