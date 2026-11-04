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

using Microsoft.AspNetCore.Authorization;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Shared.Claims;
using PAP.Web.Shared.User;

namespace PAP.Web.Shared.Authorization
{
    /// <summary>
    /// Requires an approved and not deactivated user, or an active service principal.
    /// Evaluated against the database on every request, so approval and deactivation apply immediately.
    /// A temporary lockout after failed logins only blocks new sign-ins, not existing sessions.
    /// </summary>
    public class UserApprovedHandler(UserManager manager, IServicePrincipalStore servicePrincipalStore) : AuthorizationHandler<UserApprovedRequirement>
    {
        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            UserApprovedRequirement requirement)
        {
            if (context.User?.Identity?.IsAuthenticated != true)
            {
                return;
            }

            if (context.User.FindFirst(PAPClaimTypes.PrincipalType)?.Value == nameof(PrincipalType.ServicePrincipal))
            {
                var principalId = context.User.FindFirst(PAPClaimTypes.PrincipalId)?.Value;
                var servicePrincipal = string.IsNullOrEmpty(principalId) ? null : await servicePrincipalStore.FindByIdAsync(principalId);

                if (servicePrincipal is { IsActive: true })
                    context.Succeed(requirement);
                else
                    context.Fail(new AuthorizationFailureReason(this, "Service principal is not active!"));

                return;
            }

            var userId = manager.GetUserId(context.User);
            var user = string.IsNullOrEmpty(userId) ? null : await manager.FindByIdAsync(userId);

            if (user is { IsApproved: true, IsLockedOutPermanent: false })
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail(new AuthorizationFailureReason(this, "User is not approved or deactivated!"));
            }
        }

        public override string ToString()
        {
            return $"{nameof(UserApprovedRequirement)}: Requires an approved user.";
        }
    }
}
