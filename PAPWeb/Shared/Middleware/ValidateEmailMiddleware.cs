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

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using PAP.Domain.Models.Identity;

namespace PAP.Web.Shared.Middleware
{
    public class ValidateEmailMiddleware(RequestDelegate next, IUrlHelperFactory urlHelperFactory)
    {
        public async Task Invoke(HttpContext context, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            if (context.User.Identity!.IsAuthenticated)
            {
                var user = await userManager.GetUserAsync(context.User);
                if (user != null && user.Email != context.User.Identity.Name)
                {
                    // log off user
                    await signInManager.SignOutAsync();

                    // create redirect url
                    var urlHelper = urlHelperFactory.GetUrlHelper(new ActionContext
                    {
                        HttpContext = context,
                        RouteData = context.GetRouteData(),
                        ActionDescriptor = new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor()
                    });

                    var redirectUrl = urlHelper.Action("Index", "Home");
                    context.Response.Redirect(redirectUrl!);

                    return;
                }
            }
            await next(context);
        }
    }

    public static class ValidateEmailMiddlewareExtensions
    {
        public static IApplicationBuilder UseValidateEmail(
            this IApplicationBuilder app)
        {
            ArgumentNullException.ThrowIfNull(app);
            return app.UseMiddleware<ValidateEmailMiddleware>();
        }
    }
}