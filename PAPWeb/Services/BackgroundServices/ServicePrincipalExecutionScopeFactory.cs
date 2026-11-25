// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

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
