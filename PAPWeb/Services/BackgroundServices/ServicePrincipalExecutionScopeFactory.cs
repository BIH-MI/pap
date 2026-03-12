using PAP.Web.Shared.Claims;
using PAP.Web.Shared.User;
using System.Security.Claims;

namespace PAP.Web.Services.BackgroundServices
{
    public sealed class ServicePrincipalExecutionScopeFactory : IServicePrincipalExecutionScopeFactory
    {
        private readonly IServicePrincipalStore _servicePrincipalStore;
        private readonly IServicePrincipalClaimsFactory _claimsFactory;
        private readonly IBackgroundExecutionContextAccessor _backgroundExecutionContextAccessor;

        public ServicePrincipalExecutionScopeFactory(
            IServicePrincipalStore servicePrincipalStore,
            IServicePrincipalClaimsFactory claimsFactory,
            IBackgroundExecutionContextAccessor backgroundExecutionContextAccessor)
        {
            _servicePrincipalStore = servicePrincipalStore;
            _claimsFactory = claimsFactory;
            _backgroundExecutionContextAccessor = backgroundExecutionContextAccessor;
        }

        public async Task<IDisposable> BeginAsync(
            string clientId,
            string tenantId,
            CancellationToken cancellationToken = default)
        {
            var servicePrincipal = await _servicePrincipalStore.FindByClientIdAsync(clientId, cancellationToken);

            if (servicePrincipal is null)
            {
                throw new InvalidOperationException($"ServicePrincipal '{clientId}' was not found.");
            }

            var principal = await _claimsFactory.CreateAsync(servicePrincipal, tenantId, cancellationToken);

            var oldPrincipal = _backgroundExecutionContextAccessor.Principal;
            var oldTenant = _backgroundExecutionContextAccessor.TenantId;

            _backgroundExecutionContextAccessor.Principal = principal;
            _backgroundExecutionContextAccessor.TenantId = tenantId;

            return new ResetScope(_backgroundExecutionContextAccessor, oldPrincipal, oldTenant);
        }

        private sealed class ResetScope : IDisposable
        {
            private readonly IBackgroundExecutionContextAccessor _accessor;
            private readonly ClaimsPrincipal? _oldPrincipal;
            private readonly string? _oldTenant;

            public ResetScope(
                IBackgroundExecutionContextAccessor accessor,
                ClaimsPrincipal? oldPrincipal,
                string? oldTenant)
            {
                _accessor = accessor;
                _oldPrincipal = oldPrincipal;
                _oldTenant = oldTenant;
            }

            public void Dispose()
            {
                _accessor.Principal = _oldPrincipal;
                _accessor.TenantId = _oldTenant;
            }
        }
    }
}
