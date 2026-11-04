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

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Web.Services.Ldap;
using PAP.Web.Shared.User;

namespace PAP.Web.Shared.Authentication
{
    public class ApplicationSignInManager(
       UserManager userManager,
       IHttpContextAccessor contextAccessor,
       IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory,
       IOptions<IdentityOptions> optionsAccessor,
       ILogger<SignInManager<ApplicationUser>> logger,
       IdentityContext context,
       IAuthenticationSchemeProvider schemeProvider,
       IUserConfirmation<ApplicationUser> iUserConfirmation,
       ILdapService ldapService
        ) : SignInManager<ApplicationUser>(userManager, contextAccessor, claimsFactory, optionsAccessor, logger, schemeProvider, iUserConfirmation)
    {
        public new UserManager UserManager { get; set; } = userManager ?? throw new ArgumentNullException(nameof(userManager));
        public IdentityContext _context = context ?? throw new ArgumentNullException(nameof(context));

        // The security stamp is validated during authentication, before the user and its tenants are known.
        // These lookups only concern the account of the cookie, so they run without tenant filter.
        public override async Task<ApplicationUser?> ValidateSecurityStampAsync(ClaimsPrincipal? principal)
        {
            using (_context.BeginTenantFreeLookup())
            {
                return await base.ValidateSecurityStampAsync(principal);
            }
        }

        public override async Task<ApplicationUser?> ValidateTwoFactorSecurityStampAsync(ClaimsPrincipal? principal)
        {
            using (_context.BeginTenantFreeLookup())
            {
                return await base.ValidateTwoFactorSecurityStampAsync(principal);
            }
        }

        // the principal of an account is built from all its roles in all its tenants
        public override async Task<ClaimsPrincipal> CreateUserPrincipalAsync(ApplicationUser user)
        {
            using (_context.BeginTenantFreeLookup())
            {
                return await base.CreateUserPrincipalAsync(user);
            }
        }

        private async Task<bool> IsTfaEnabled(ApplicationUser user)
            => UserManager.SupportsUserTwoFactor &&
            await UserManager.GetTwoFactorEnabledAsync(user) &&
            (await UserManager.GetValidTwoFactorProvidersAsync(user)).Count > 0;

        public virtual async Task<SignInResult> PasswordSignInAsync(string userName, string password, bool isPersistent, bool lockoutOnFailure, bool local = true)
        {
            if (string.IsNullOrEmpty(userName))
            {
                return SignInResult.Failed;
            }

            if (!local)
            {
                // ldap login and retrieve user data - email / username
                bool authenticated = await ldapService.Authenticate(userName, password);


                if (!authenticated)
                {
                    return SignInResult.Failed;
                }

                var ldapUser = await ldapService.SearchUserByUsernameAsync(userName);
                if (ldapUser is null || string.IsNullOrWhiteSpace(ldapUser.Email))
                {
                    return SignInResult.Failed;
                }

                userName = ldapUser.Email;
            }

            var user = await UserManager.FindByNameAsync(userName);
            if (user == null)
            {
                return SignInResult.Failed;
            }

            return await PasswordSignInAsync(user, password, isPersistent, lockoutOnFailure, local);
        }

        public virtual async Task<SignInResult> PasswordSignInAsync(ApplicationUser user, string password, bool isPersistent, bool lockoutOnFailure, bool local = true)
        {
            ArgumentNullException.ThrowIfNull(user);

            var attempt = await CheckPasswordSignInAsync(user, password, lockoutOnFailure, local);
            return attempt.Succeeded
                ? await SignInOrTwoFactorAsync(user, isPersistent)
                : attempt;
        }

        public virtual async Task<SignInResult> CheckPasswordSignInAsync(ApplicationUser user, string password, bool lockoutOnFailure, bool local = true)
        {
            ArgumentNullException.ThrowIfNull(user);

            var error = await PreSignInCheck(user);
            if (error != null)
            {
                return error;
            }

            bool success = true;
            if (local)
            {
                success = await UserManager.CheckPasswordAsync(user, password);
            }

            if (success)
            {
                var alwaysLockout = AppContext.TryGetSwitch("Microsoft.AspNetCore.Identity.CheckPasswordSignInAlwaysResetLockoutOnSuccess", out var enabled) && enabled;

                // Only reset the lockout when not in quirks mode if either TFA is not enabled or the client is remembered for TFA.
                if (alwaysLockout || !await IsTfaEnabled(user) || await IsTwoFactorClientRememberedAsync(user))
                {
                    await ResetLockout(user);
                }

                await UserManager.SetLastLoginDateAsync(user.UserName, DateTimeOffset.UtcNow);

                return SignInResult.Success;
            }

            Logger.LogWarning(new EventId(2, "InvalidPassword"), "User failed to provide the correct password.");

            if (UserManager.SupportsUserLockout && lockoutOnFailure)
            {
                // If lockout is requested, increment access failed count which might lock out the user
                await UserManager.AccessFailedAsync(user);
                if (await UserManager.IsLockedOutAsync(user))
                {
                    return await LockedOut(user);
                }
            }

            return SignInResult.Failed;
        }
    }
}
