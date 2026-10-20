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

using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;

namespace PAP.Web.Test.Integration.Infrastructure
{
    /// <summary>
    /// Authenticates the user given in the <see cref="UserHeader"/> header. The principal is built by the
    /// productive <see cref="IUserClaimsPrincipalFactory{TUser}"/>, so permission and tenant claims are real.
    /// The lookup runs in its own scope so the query filter state of the request scope stays untouched.
    /// </summary>
    public class TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IServiceScopeFactory scopeFactory)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        public const string SchemeName = "Test";
        public const string SelectorScheme = "TestOrCookie";
        public const string UserHeader = "X-Test-User";

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue(UserHeader, out var userId) || string.IsNullOrEmpty(userId))
                return AuthenticateResult.NoResult();

            using var scope = scopeFactory.CreateScope();
            scope.ServiceProvider.GetRequiredService<IdentityContext>().DisableTenantFilter = true;

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = await userManager.FindByIdAsync(userId!);
            if (user is null)
                return AuthenticateResult.Fail($"Unknown test user {userId}");

            var factory = scope.ServiceProvider.GetRequiredService<IUserClaimsPrincipalFactory<ApplicationUser>>();
            var principal = await factory.CreateAsync(user);

            return AuthenticateResult.Success(new AuthenticationTicket(principal, SchemeName));
        }
    }
}
