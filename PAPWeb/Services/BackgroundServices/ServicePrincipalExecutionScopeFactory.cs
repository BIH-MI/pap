using PAP.Web.Shared.Claims;
using PAP.Web.Shared.User;

namespace PAP.Web.Services.BackgroundServices
{
    public sealed class ServicePrincipalExecutionScopeFactory : IServicePrincipalExecutionScopeFactory
    {
        private readonly IServicePrincipalStore _servicePrincipalStore;
        private readonly IServicePrincipalClaimsFactory _claimsFactory;

        public ServicePrincipalExecutionScopeFactory(
            IServicePrincipalStore servicePrincipalStore,
            IServicePrincipalClaimsFactory claimsFactory)
        {
            _servicePrincipalStore = servicePrincipalStore;
            _claimsFactory = claimsFactory;
        }

        public async Task<ServicePrincipalExecutionContext> CreateAsync(
            string clientId,
            string tenantId,
            CancellationToken cancellationToken = default)
        {
            var servicePrincipal = await _servicePrincipalStore.FindByClientIdAsync(clientId, cancellationToken) ?? throw new InvalidOperationException($"ServicePrincipal '{clientId}' was not found.");
            var principal = await _claimsFactory.CreateAsync(servicePrincipal, tenantId, cancellationToken);

            return new ServicePrincipalExecutionContext
            {
                Principal = principal,
                TenantId = tenantId
            };
        }
    }
}
