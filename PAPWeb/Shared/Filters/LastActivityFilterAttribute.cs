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
using PAP.Web.Shared.User;

namespace PAP.Web.Shared.Filters
{
    public class LastActivityFilterAttribute(UserManager usermanager) : ActionFilterAttribute
    {
        private readonly UserManager _userManager = usermanager;

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var user = context.HttpContext.User;

            if (user?.Identity?.IsAuthenticated == true)
            {
                var name = user.Identity?.Name;
                if (!string.IsNullOrWhiteSpace(name))
                {
                    await _userManager.SetLastActivityDateAsync(name, DateTime.UtcNow);
                }
            }

            await next();
        }
    }
}