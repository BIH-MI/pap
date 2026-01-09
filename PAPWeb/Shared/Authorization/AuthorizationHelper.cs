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

using Npgsql.EntityFrameworkCore.PostgreSQL.Query.Internal;
using PAP.Web.Shared.Claims;
using System.Security.Claims;

namespace PAP.Web.Shared.Authorization
{
    public static class AuthorizationHelper
    {
        public static bool ContextHasPermission(HttpContext context, string permission, string? tenantId = null)
        {
            if (context == null) return false;

            return ContextHasPermission(context.User, permission, tenantId);
        }

        public static bool ContextHasPermission(ClaimsPrincipal user, string permission, string? tenantId = null)
        {
            var claimPermissions = GetPermissions(user);

            if (tenantId != null)
            {
                var expected = $"{tenantId}:{permission}";
                return claimPermissions.Any(p => p.Equals(expected, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                return claimPermissions.Any(p =>
                {
                    var parts = p.Split(':', 2);
                    return parts.Length == 2 && parts[1].Equals(permission, StringComparison.OrdinalIgnoreCase);
                });
            }
        }

        //public static bool ContextHasTenantPermission(HttpContext context, string tenantId, string permission)
        //{
        //    if (context == null) return false;

        //    return ContextHasTenantPermission(context.User, tenantId, permission);
        //}



        //public static bool ContextHasTenantPermission(ClaimsPrincipal user, string tenantId, string permission)
        //{
        //    var expected = $"{tenantId}:{permission}";
        //    var claimPermissions = GetPermissions(user); 

        //    return claimPermissions.Contains(expected);
        //}

        public static IEnumerable<string> GetPermissions(HttpContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            return GetPermissions(context.User);
        }

        public static IEnumerable<string> GetPermissions(ClaimsPrincipal user)
        {
            if (!user.HasClaim(c => c.Type == PAPClaimTypes.Permission))
            {
                return [];
            }

            var claimPermissions = user.FindAll(c => c.Type == PAPClaimTypes.Permission)
                .Select(claim => claim.Value);

            return [.. claimPermissions];
        }

        public static bool CurrentIsUser(HttpContext context, string userId)
        {
            if (context == null) return false;

            const string userIdClaim = ClaimTypes.NameIdentifier;
            if (!context.User.HasClaim(c => c.Type == userIdClaim))
            {
                return false;
            }

            var claimUserId = context.User.FindFirstValue(userIdClaim);

            return userId.Equals(claimUserId);
        }
    }
}