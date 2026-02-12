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
using PAP.Domain.Tenant;

namespace PAP.Web.Shared.Authorization
{
    public class PermissionHandler(ILogger<PermissionHandler> logger, ITenantAccessor<string> tenantAcessor) : AuthorizationHandler<PermissionRequirement>
    {
        private readonly ILogger<PermissionHandler> _logger = logger;
        private readonly ITenantAccessor<string> _tenantAcessor = tenantAcessor;
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            // permissions separated by commas
            var permissions = requirement.Permission.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var tenantIds = _tenantAcessor.Tenants;

            if (tenantIds is null || tenantIds!.Count == 0) return Task.CompletedTask;

            // check if the user has at least one of the permissions for its tenants
            // if no tenantId is specified, check for permissions without tenantId
            if (string.IsNullOrEmpty(requirement.TenantId) &&
                permissions.Any(permission => AuthorizationHelper.ContextHasPermission(context.User, permission)))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            var matchingTenant = tenantIds
                .FirstOrDefault(tenantId => permissions.Any(permission => AuthorizationHelper.ContextHasPermission(context.User, permission, tenantId)));

            if (matchingTenant != null)
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // if none of the authorisations match, log which ones were checked
            string errorMessage = $"Authorization failed. Checked permissions: {string.Join(", ", permissions)}";

            // write errormessage to log
            _logger.LogWarning("{ErrorMessage}", errorMessage);

            return Task.CompletedTask;
        }
    }
}