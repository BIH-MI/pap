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

using Microsoft.AspNetCore.Mvc.Filters;
using PAP.Domain.DAL;

namespace PAP.Web.Shared.Filters
{
    /// <summary>
    /// Identity flows (sign-in, registration, password reset, two-factor, user creation) must find accounts
    /// without tenant context and check global uniqueness. Only for the account controller of the identity area (F08).
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class TenantFreeIdentityLookupAttribute : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var identityContext = context.HttpContext.RequestServices.GetRequiredService<IdentityContext>();
            using (identityContext.BeginTenantFreeLookup())
            {
                await next();
            }
        }
    }
}
