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
using PAP.Web.Shared.Claims;

namespace PAP.Web.Shared.Authorization
{
    public class PermissionHandler(ILogger<PermissionHandler> logger, ITenantAccessor<string> tenantAcessor) : AuthorizationHandler<PermissionRequirement>
    {
        private readonly ILogger<PermissionHandler> _logger = logger;
        private readonly ITenantAccessor<string> _tenantAcessor = tenantAcessor;
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            // permissions separated by commas (any of them)
            var permissions = requirement.Permission.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            // tenants of the checked principal; the request tenants only apply if the principal has none (background scope)
            var tenantIds = context.User.FindAll(PAPClaimTypes.TenantKey).Select(c => c.Value).ToList();
            if (tenantIds.Count == 0)
                tenantIds = [.. _tenantAcessor.Tenants ?? []];

            if (tenantIds.Count == 0) return Task.CompletedTask;

            // with a tenant: exactly this tenant, the principal must be member of it.
            // without a tenant: the permission in at least one of the principal's tenants (coarse endpoint checks only)
            var candidateTenants = string.IsNullOrEmpty(requirement.TenantId)
                ? tenantIds
                : tenantIds.Where(t => string.Equals(t, requirement.TenantId, StringComparison.OrdinalIgnoreCase)).ToList();

            if (candidateTenants.Any(tenantId => permissions.Any(permission => AuthorizationHelper.ContextHasPermission(context.User, permission, tenantId))))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // if none of the authorisations match, log which ones were checked
            string errorMessage = $"Authorization failed. Checked permissions: {string.Join(", ", permissions)}" +
                (string.IsNullOrEmpty(requirement.TenantId) ? string.Empty : $" in tenant {requirement.TenantId}");

            // write errormessage to log
            _logger.LogWarning("{ErrorMessage}", errorMessage);

            return Task.CompletedTask;
        }
    }
}