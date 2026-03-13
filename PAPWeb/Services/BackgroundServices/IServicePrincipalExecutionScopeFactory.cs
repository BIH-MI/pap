using PAP.Web.Shared.Claims;

namespace PAP.Web.Services.BackgroundServices
{
    public interface IServicePrincipalExecutionScopeFactory
    {
        Task<ServicePrincipalExecutionContext> CreateAsync(
        string clientId,
        string tenantId,
        CancellationToken cancellationToken = default);
    }
}
