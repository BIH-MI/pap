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
using PAP.Web.Shared.Claims;
using System.Security.Claims;

namespace PAP.Web.Shared.Tenant
{
    internal class TenantMiddleware<T, K>(RequestDelegate next)
        where T : ApplicationTenant
    {
        public async Task Invoke(HttpContext context, TenantService<T, K> tenantService)
        {
            if (context.User.Identity!.IsAuthenticated && !context.User.Claims.Any(c => c.Type.Equals(PAPClaimTypes.TenantKey)))
            {
                var tenants = await tenantService.GetTenantsAsync();
                var identity = (ClaimsIdentity)context.User.Identity;
                foreach (var tenant in tenants)
                {
                    identity.AddClaim(new Claim(PAPClaimTypes.TenantKey, tenant.Id.ToString()));
                }
            }

            // Continue processing
            if (next != null)
                await next(context);
        }
    }
}