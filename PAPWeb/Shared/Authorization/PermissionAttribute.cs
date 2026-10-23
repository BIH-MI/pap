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

namespace PAP.Web.Shared.Authorization
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    /// <summary>
    /// Coarse endpoint check: the user holds at least one of the permissions in one of his tenants.
    /// Decisions about a concrete project are made against the project's tenant, e.g. with
    /// <see cref="Filters.ProjectTenantPermissionFilter"/> or <c>AuthorizePermissionInTenantAsync</c>.
    /// </summary>
    public class PermissionAttribute : AuthorizeAttribute
    {
        public PermissionAttribute(params string[] permissions)
        {
            // legacy permissions are accepted until all checks use catalog v2 (P1-3)
            if (permissions.Any(p => !PAPPermissions.IsValidPermission(p) && !LegacyPermissions.IsLegacyPermission(p)))
            {
                throw new ArgumentException("Invalid permission in attribute detected.");
            }
            Policy = string.Join(',', permissions);
        }
    }
}