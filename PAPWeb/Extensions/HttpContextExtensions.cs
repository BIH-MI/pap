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

using PAP.Web.Shared.Claims;
using System.Security.Claims;

namespace PAP.Web.Extensions
{
    public static class HttpContextExtensions
    {
        public static bool IsAjax(this HttpRequest? request, string httpVerb = "")
        {
            if (request == null)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(httpVerb) && !request.Method.Equals(httpVerb, StringComparison.CurrentCultureIgnoreCase))
            {
                return false;
            }

            return request.Headers.XRequestedWith == "XMLHttpRequest";
        }

        public static List<string> GetTenantsWithAnyPermission(this ClaimsPrincipal user, params string[] permissions)
        {
            if (user?.Identity is not { IsAuthenticated: true }) return [];

            var permissionSet = new HashSet<string>(permissions, StringComparer.OrdinalIgnoreCase);

            return [.. user.FindAll(PAPClaimTypes.Permission)
                .Select(c => c.Value)
                .Where(v =>
                {
                    var parts = v.Split(':');
                    return parts.Length == 2 && permissionSet.Contains(parts[1]);
                })
                .Select(v => v.Split(':')[0])
                .Distinct(StringComparer.OrdinalIgnoreCase)];
        }
    }
}