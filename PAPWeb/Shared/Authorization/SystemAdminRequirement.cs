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
using PAP.Web.Shared.User;

namespace PAP.Web.Shared.Authorization
{
    /// <summary>Requires the system administrator flag of the user (not a tenant permission).</summary>
    public class SystemAdminRequirement : IAuthorizationRequirement
    {
        public const string PolicyName = "SystemAdmin";
    }

    /// <summary>Reads the flag from the database on every check, so revoking it applies immediately.</summary>
    public class SystemAdminHandler(UserManager manager) : AuthorizationHandler<SystemAdminRequirement>
    {
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, SystemAdminRequirement requirement)
        {
            if (context.User?.Identity?.IsAuthenticated != true)
                return;

            var userId = manager.GetUserId(context.User);
            var user = string.IsNullOrEmpty(userId) ? null : await manager.FindByIdAsync(userId);

            if (user is { IsSystemAdmin: true, IsApproved: true, IsLockedOutPermanent: false })
                context.Succeed(requirement);
        }
    }

    public static class SystemAdminAuthorizationExtensions
    {
        public static async Task<bool> IsSystemAdminAsync(this IAuthorizationService authService, System.Security.Claims.ClaimsPrincipal user) =>
            (await authService.AuthorizeAsync(user, SystemAdminRequirement.PolicyName)).Succeeded;
    }
}
