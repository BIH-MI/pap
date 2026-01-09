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

namespace PAP.Web.Shared.Tenant
{
    public static class HttpContextExtensions
    {
        /// <summary>
        /// Returns the current tenant name.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <returns></returns>
        public static List<string> GetTenants(this HttpContext context)
        {
            return GetTenantsClaimVaue(context, PAPClaimTypes.TenantKey);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        private static List<string> GetTenantsClaimVaue(HttpContext context, string contextKey)
        {
            if (context is null) return [];
            var user = context.User;
            if (!user.Claims.Any(c => c.Type.Equals(contextKey))) return [];

            return user.Claims.Where(c => c.Type.Equals(contextKey)).Select(c => c.Value).ToList();
        }
    }
}