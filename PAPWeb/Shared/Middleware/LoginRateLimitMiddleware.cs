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

using System.Security.Cryptography;
using System.Text;

namespace PAP.Web.Shared.Middleware
{
    public sealed class LoginRateLimitMiddleware(RequestDelegate next)
    {
        public const string AccountKeyItem = "LoginRateLimitAccountKey";

        public async Task InvokeAsync(HttpContext context)
        {
            if (HttpMethods.IsPost(context.Request.Method)
                && context.Request.Path.Value?.EndsWith("/Account/Login", StringComparison.OrdinalIgnoreCase) == true
                && context.Request.HasFormContentType
                && (!context.Request.ContentLength.HasValue || context.Request.ContentLength.Value <= 32 * 1024))
            {
                var form = await context.Request.ReadFormAsync();
                var identifier = form["Email"].ToString().Trim();

                if (!string.IsNullOrEmpty(identifier))
                {
                    context.Items[AccountKeyItem] = Convert.ToHexString(
                        SHA256.HashData(Encoding.UTF8.GetBytes(identifier.ToUpperInvariant())));
                }
            }

            await next(context);
        }
    }
}
