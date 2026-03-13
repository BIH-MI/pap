using System.Security.Claims;

namespace PAP.Web.Services.BackgroundServices
{
    public interface IBackgroundExecutionContextAccessor
    {
        ClaimsPrincipal? Principal { get; set; }
        string? TenantId { get; set; }

        IDisposable BeginScope(ClaimsPrincipal principal, string tenantId);
    }
}
