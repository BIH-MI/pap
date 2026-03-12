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

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Shared.Tenant;
using System.Security.Claims;

namespace PAP.Web.Shared.Claims
{
    public class PAPUserClaimsPrincipalFactory(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IOptions<IdentityOptions> optionsAccessor,
        IUserRoleTenantManager userRoleTenantManager)
        : UserClaimsPrincipalFactory<ApplicationUser, ApplicationRole>(userManager, roleManager, optionsAccessor)
    {
        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);

            var existingPermissionClaims = identity.FindAll(PAPClaimTypes.Permission).ToList();
            // remove common role permissions
            foreach (var claim in existingPermissionClaims)
            {
                identity.RemoveClaim(claim);
            }

            // remove all common roles
            var existingRoleClaims = identity.FindAll(ClaimTypes.Role).ToList();
            foreach (var claim in existingRoleClaims)
            {
                identity.RemoveClaim(claim);
            }

            // add distinct roles
            existingRoleClaims
                .Distinct(new ClaimComparer())
                .ToList()
                .ForEach(role => identity.AddClaim(new Claim(ClaimTypes.Role, role.Value)));

            var papClaims = await userRoleTenantManager.GetClaimsAsync(user, null, default);

            foreach (var claim in papClaims)
            {
                identity.AddClaim(claim);
            }

            // principal_id
            var existingPrincipalId = identity.FindFirst(PAPClaimTypes.PrincipalId);
            if (existingPrincipalId is not null)
            {
                identity.RemoveClaim(existingPrincipalId);
            }
            identity.AddClaim(new Claim(PAPClaimTypes.PrincipalId, user.Id));

            // principal_type
            var existingPrincipalType = identity.FindFirst(PAPClaimTypes.PrincipalType);
            if (existingPrincipalType is not null)
            {
                identity.RemoveClaim(existingPrincipalType);
            }
            identity.AddClaim(new Claim(PAPClaimTypes.PrincipalType, PrincipalType.User.ToString()));

            // add language
            if (!string.IsNullOrWhiteSpace(user.Language))
            {
                // Optional: bestehenden Claim ersetzen (falls vorhanden)
                var existing = identity.FindFirst(PAPClaimTypes.Language);
                if (existing is not null)
                    identity.RemoveClaim(existing);

                identity.AddClaim(new Claim(PAPClaimTypes.Language, user.Language));
            }

            return identity;
        }
    }
}