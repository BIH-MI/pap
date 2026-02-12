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

using Microsoft.AspNetCore.Localization;
using PAP.Web.Shared.Claims;
using System.Globalization;
using System.Security.Claims;

namespace PAP.Web.Shared.Middleware
{
    public class RequestCultureMiddleware(RequestDelegate next)
    {
        private readonly RequestDelegate _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            // current culture
            string currentCulture = CultureInfo.CurrentCulture.Name;

            // change culture if it is different to current culture
            if (context.User.Identity!.IsAuthenticated &&
                context.User.Claims.Any(claim => claim.Type == PAPClaimTypes.Language) &&
                !context.User.FindFirstValue(PAPClaimTypes.Language)!.Equals(currentCulture))
            {
                var culture = new CultureInfo(context.User.FindFirstValue(PAPClaimTypes.Language)!);

                CultureInfo.CurrentCulture = culture;
                CultureInfo.CurrentUICulture = culture;

                context.Response.Cookies.Append(
                    CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                    new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(30) }
                );
            }

            // Call the next delegate/middleware in the pipeline.
            await _next(context);
        }
    }

    /// <summary>
    /// Expose middleware with extension method.
    /// </summary>
    public static class RequestCultureMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestCulture(
            this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestCultureMiddleware>();
        }
    }
}