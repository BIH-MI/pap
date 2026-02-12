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