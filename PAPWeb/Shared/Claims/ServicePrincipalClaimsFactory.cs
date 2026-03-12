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
