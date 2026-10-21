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

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Shared.Claims;

namespace PAP.Web.Shared.Authorization.Access
{
    /// <summary>
    /// Replaces tenant and permission claims of the cookie by the current effective access on every request,
    /// so revoking roles, tenants or permissions applies with the next request. Deleted or deactivated
    /// accounts become anonymous immediately. Service principals keep their claims (own execution scope).
    /// </summary>
    public class PapClaimsTransformation(EffectiveAccessResolver resolver) : IClaimsTransformation
    {
        public const string ResolvedClaimType = "pap:access_resolved";

        public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
        {
            if (principal.Identity is not ClaimsIdentity { IsAuthenticated: true }
                || principal.HasClaim(c => c.Type == ResolvedClaimType)
                || principal.FindFirstValue(PAPClaimTypes.PrincipalType) == nameof(PrincipalType.ServicePrincipal))
            {
                return principal;
            }

            var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return principal;

            var access = await resolver.GetAsync(userId);
            if (access is null || access.IsLockedOutPermanent)
                return new ClaimsPrincipal(new ClaimsIdentity());

            var transformed = principal.Clone();
            var identity = (ClaimsIdentity)transformed.Identity!;

            foreach (var claim in identity.FindAll(c => c.Type is PAPClaimTypes.Permission or PAPClaimTypes.TenantKey).ToList())
            {
                identity.RemoveClaim(claim);
            }

            foreach (var tenant in access.Tenants)
            {
                identity.AddClaim(new Claim(PAPClaimTypes.TenantKey, tenant));
            }

            foreach (var permission in access.TenantPermissions)
            {
                identity.AddClaim(new Claim(PAPClaimTypes.Permission, permission));
            }

            identity.AddClaim(new Claim(ResolvedClaimType, "true"));
            return transformed;
        }
    }
}
