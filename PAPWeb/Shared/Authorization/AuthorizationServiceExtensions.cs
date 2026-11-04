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
using System.Security.Claims;

namespace PAP.Web.Shared.Authorization
{
    public static class AuthorizationServiceExtensions
    {
        public static async Task<bool> AuthorizePermissionAsync(
        this IAuthorizationService authService,
        ClaimsPrincipal user,
        string permission,
        string? tenantId = null)
        {
            var requirement = new PermissionRequirement(permission, tenantId);
            var result = await authService.AuthorizeAsync(user, null, requirement);
            return result.Succeeded;
        }

        /// <summary>
        /// Checks whether the user holds at least one of the permissions in exactly the given tenant.
        /// Fails closed: without a tenant the check is denied instead of falling back to "any tenant".
        /// Use it for every decision about a concrete resource (the tenant is the resource's tenant).
        /// </summary>
        public static async Task<bool> AuthorizePermissionInTenantAsync(
        this IAuthorizationService authService,
        ClaimsPrincipal user,
        string? tenantId,
        params string[] permissions)
        {
            if (string.IsNullOrWhiteSpace(tenantId) || permissions.Length == 0)
                return false;

            return await authService.AuthorizePermissionsAsync(user, tenantId, permissions);
        }

        public static async Task<bool> AuthorizePermissionsAsync(
        this IAuthorizationService authService,
        ClaimsPrincipal user,
        string? tenantId = null,
        params string[] permissions)
        {
            var permissionString = string.Join(',', permissions);
            var requirement = new PermissionRequirement(permissionString, tenantId);

            var result = await authService.AuthorizeAsync(user, null, requirement);
            return result.Succeeded;
        }
    }
}