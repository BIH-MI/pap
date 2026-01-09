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
    public class PermissionAttribute : AuthorizeAttribute
    {
        public string[]? Tenants { get; set; }

        public PermissionAttribute(params string[] permissions)
        {
            if (permissions.Any(p => !PAPPermissions.IsValidPermission(p)))
            {
                throw new ArgumentException("Invalid permission in attribute detected.");
            }
            Policy = BuildPolicyName(permissions, Tenants);
        }

        private static string BuildPolicyName(string[] permissions, string[]? tenants)
        {
            if (tenants is null || tenants.Length == 0)
            {
                return string.Join(',', permissions);
            }

            var combined = tenants
                .SelectMany(t => permissions.Select(p => $"{t}:{p}"));

            return string.Join(',', combined);
        }
    }
}