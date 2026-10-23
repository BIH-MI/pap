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
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;
using PAP.Domain.Models.Identity;
using PAP.Resources;
using PAP.Web.Areas.Identity.Models.AccountViewModels;
using PAP.Web.Extensions;
using PAP.Web.Shared.Filters;
using PAP.Web.Services.EmailService;
using PAP.Web.Services.Ldap;
using PAP.Web.Shared.Authentication;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Person;
using PAP.Web.Shared.Tenant;
using PAP.Web.Shared.User;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;

namespace PAP.Web.Areas.Identity.Controllers
{
    [Area("Identity")]
    [TenantFreeIdentityLookup]
    public class AccountController(UserManager userManager,
                             PersonManager personManager,
                             ApplicationSignInManager signInManager,
                             IStringLocalizer<Resource> localizer,
                             TenantManager tenantManager,
                             IUserRoleTenantManager userRoleTenantManager,
                             ILdapService ldapService,
                             ILogger<AccountController> logger) : BaseController<AccountController>(logger)
    {

        //
        // GET: /Account/Login
        [HttpGet]
        [AllowAnonymous]
        [EnableRateLimiting("login-get")]
        public IActionResult Login(string? email = null, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            var login = TempData["islogin"] != null && (bool)TempData["islogin"]!;
            var registration = TempData["IsRegistration"] != null && (bool)TempData["IsRegistration"]!;
            var organisational = TempData["Organisational"] != null && (bool)TempData["Organisational"]!;

            return View(new LoginViewModel() { IsLogin = login, Email = email ?? string.Empty, IsRegistration = registration, Organisational = organisational });
        }

        // POST: /Account/Login
        [HttpPost]
        [AllowAnonymous]
        [EnableRateLimiting("login-post")]
        public async Task<IActionResult> Login(
            LoginViewModel model,
            [FromServices] PermissionManager permissionManager,
            [FromServices] IEmailService emailService,
            [FromServices] IConfiguration configuration,
            string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            bool isEmail = IsEmail(model.Email);
            bool isPasswordMissing = string.IsNullOrEmpty(model.Password);
            var ldapUser = await LdapAccountResolver.FindAsync(ldapService, model.Email);
            bool org = ldapUser is not null;

            var existingUser = isEmail
                ? await userManager.FindByEmailAsync(model.Email)
                : await userManager.FindByADUsernameAsync(model.Email);

            // === Handle missing password ===
            if (isPasswordMissing)
            {
                TempData["Organisational"] = org;
                TempData["IsLogin"] = existingUser is not null;
                TempData["IsRegistration"] = existingUser is null && !model.IsLogin;

                return RedirectToAction("Login", new { email = model.Email, returnUrl });
            }

            // === LOGIN ===
            if (model.IsLogin)
            {
                string username = model.Email;

                if (isEmail)
                {
                    var user = await userManager.FindByEmailAsync(model.Email);

                    if (user?.ADUserName is not null)
                    {
                        username = user.ADUserName;
                    }
                    else if (ldapUser is not null)
                    {
                        // Email from domain, but no AD user. It's a local account
                        org = false;
                    }
                }

                var result = await signInManager.PasswordSignInAsync(username, model.Password, model.RememberMe, lockoutOnFailure: false, local: !org);

                if (result.IsLockedOut)
                {
                    Logger.LogWarning(2, "User account locked out.");
                    return View("Lockout");
                }

                if (result.IsNotAllowed)
                {
                    await signInManager.SignOutAsync();
                    return View(nameof(RegistrationStatus));
                }

                if (result.RequiresTwoFactor)
                {
                    return RedirectToAction(nameof(SendCode), new { ReturnUrl = returnUrl, model.RememberMe });
                }

                if (result.Succeeded)
                {
                    Logger.LogInformation(1, "User {User} logged in.", model.Email);
                    return RedirectToLocal(returnUrl);
                }

                ModelState.AddModelError(string.Empty, localizer["LoginError"]);
                return View(model);
            }

            // === REGISTRATION ===
            var cultureName = Request.HttpContext.Features.Get<IRequestCultureFeature>()?.RequestCulture.Culture.Name ?? "de";

            // organisational accounts are requesters in all tenants; external accounts get the role on approval (F20)
            var stdRoleTenants = org ? (await tenantManager.GetAllAsync()).Select(t => t.Id).ToList() : [];
            var registerResult = await RegisterUser(model.Email, model.Password, org, cultureName, configuration["StdRole"]!, stdRoleTenants, ldapUser: ldapUser);

            if (!registerResult.Succeeded)
            {
                AddErrors(registerResult);
                return View(model);
            }

            var newUser = isEmail
                ? await userManager.FindByEmailAsync(model.Email)
                : await userManager.FindByADUsernameAsync(model.Email);

            var principle = await signInManager.CreateUserPrincipalAsync(newUser!);
            await HttpContext.SignInAsync(
                IdentityConstants.ApplicationScheme,
                principle,
                new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe
                });
            foreach (var usr in await permissionManager.GetUsersForPermission(PAPPermissions.NameFor(PAPResource.Users, PAPAction.Approve)))
            {
                await emailService.InformAboutNewUserAsync(model.Email, usr.Email);
            }

            if (org)
            {
                await emailService.WelcomeAsync(newUser!.Email);

                return RedirectToAction(nameof(Web.Controllers.HomeController.Index), "Home", new { area = "" });
            }

            var code = await userManager.GenerateEmailConfirmationTokenAsync(newUser!);
            var encodedCode = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = Url.Action("ConfirmEmail", "Account", new { newUser!.Id, code = encodedCode }, protocol: Request.Scheme);

            await emailService.WelcomeAndComfirmAsync(model.Email, callbackUrl ?? string.Empty);

            return RedirectToAction("RegistrationStatus");
        }


        [AllowAnonymous]
        [EnableRateLimiting("validate-username")]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<JsonResult> ValidateUsernameOrEmail(string Email, [FromServices] IStringLocalizer<ValidationErrorMessageResource> validationLocalizer)
        {
            if (string.IsNullOrEmpty(Email))
            {
                string message = validationLocalizer["ValidateUsernameOrEmail"];
                return Json(message);
            }
            if (Email.Contains('@') && IsEmail(Email))
            {
                return Json(true);
            }

            bool userOk = (await LdapAccountResolver.FindAsync(ldapService, Email)) is not null;
            if (userOk)
            {
                return Json(true);
            }
            else
            {
                string message = validationLocalizer["ValidateUsernameOrEmail"];
                return Json(message);
            }
        }


        //
        // POST: /Account/LogOff
        [HttpPost]
        public async Task<IActionResult>? LogOff(string? returnUrl = null)
        {
            await signInManager.SignOutAsync();
            Logger.LogInformation(4, "User logged out.");

            return RedirectToLocal(returnUrl);
        }

        //
        // POST: /Account/ExternalLogin
        [HttpPost]
        [AllowAnonymous]
        public IActionResult ExternalLogin(string provider, string? returnUrl = null)
        {
            // Request a redirect to the external login provider.
            var redirectUrl = Url.Action("ExternalLoginCallback", "Account", new { ReturnUrl = returnUrl });
            var properties = signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

        //
        // GET: /Account/ExternalLoginCallback
        [HttpGet]
        [AllowAnonymous]
        [EnableRateLimiting("external-login-callback")]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
        {
            if (remoteError != null)
            {
                ModelState.AddModelError(string.Empty, $"Error from external provider: {remoteError}");
                return View(nameof(Login));
            }

            var info = await signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                return RedirectToAction(nameof(Login));
            }

            // Sign in the user with this external login provider if the user already has a login.
            var result = await signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false);
            if (result.Succeeded)
            {
                // Update any authentication tokens if login succeeded
                await signInManager.UpdateExternalAuthenticationTokensAsync(info);

                Logger.LogInformation(5, "User logged in with {Name} provider.", info.LoginProvider);
                return RedirectToLocal(returnUrl);
            }

            if (result.RequiresTwoFactor)
            {
                return RedirectToAction(nameof(SendCode), new { ReturnUrl = returnUrl });
            }

            if (result.IsLockedOut)
            {
                return View("Lockout");
            }
            else
            {
                // If the user does not have an account, then ask the user to create an account.
                ViewData["ReturnUrl"] = returnUrl;
                ViewData["ProviderDisplayName"] = info.ProviderDisplayName;
                var email = info.Principal.FindFirstValue(ClaimTypes.Email);
                return View("ExternalLoginConfirmation", new ExternalLoginConfirmationViewModel { Email = email });
            }
        }

        //
        // POST: /Account/ExternalLoginConfirmation
        [HttpPost]
        [AllowAnonymous]
        [EnableRateLimiting("external-login-confirmation")]
        public async Task<IActionResult> ExternalLoginConfirmation(ExternalLoginConfirmationViewModel model, string? returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                // Get the information about the user from the external login provider
                var info = await signInManager.GetExternalLoginInfoAsync();
                if (info == null)
                {
                    return View("ExternalLoginFailure");
                }

                var user = new ApplicationUser { UserName = model.Email!, Email = model.Email! };
                var result = await userManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    result = await userManager.AddLoginAsync(user, info);
                    if (result.Succeeded)
                    {
                        await signInManager.SignInAsync(user, isPersistent: false);
                        Logger.LogInformation(6, "User created an account using {Name} provider.", info.LoginProvider);

                        // Update any authentication tokens as well
                        await signInManager.UpdateExternalAuthenticationTokensAsync(info);

                        return RedirectToLocal(returnUrl);
                    }
                }

                AddErrors(result);
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        // GET: /Account/ConfirmEmail
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(string? id, string? code)
        {
            if (id == null || code == null)
            {
                return View("Error");
            }

            var user = await userManager.FindByIdAsync(id);
            if (user == null)
            {
                return View("Error");
            }

            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            var result = await userManager.ConfirmEmailAsync(user, code);

            return View(result.Succeeded ? "ConfirmEmail" : "Error");
        }

        // GET: /Account/ConfirmEmail
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmChangedEmail(string? userId, string? newemail, string? code)
        {
            if (userId == null || code == null || newemail == null)
            {
                return View("Error");
            }

            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return View("Error");
            }

            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));

            IdentityResult result;
            try
            {
                result = await userManager.ChangeEmailAsync(user, newemail, code);
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
            {
                // the address was taken by another account between request and confirmation (unique index)
                Logger.LogWarning(ex, "Email change of user {UserId} failed at the database.", user.Id);
                this.AddNotification(IdentityMessages.EmailAlreadyInUse(localizer), NotificationType.Warning);
                return View("Error");
            }

            if (result.Succeeded)
            {
                await personManager.ChangeEmailByUserIdAsync(user.Id, newemail);
                this.AddNotification(localizer["EmailChanged"], NotificationType.Success);
                Logger.LogInformation(3, "User changed their email successfully.");
            }
            else if (IdentityMessages.IsDuplicateEmail(result))
            {
                this.AddNotification(IdentityMessages.EmailAlreadyInUse(localizer), NotificationType.Warning);
                Logger.LogInformation(3, "Email change of user {UserId} rejected: address already in use.", user.Id);
            }

            return View(result.Succeeded ? "ConfirmEmail" : "Error");
        }

        //
        // GET: /Account/ForgotPassword
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        //
        // POST: /Account/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [EnableRateLimiting("forgot-password")]
        public async Task<IActionResult> ForgotPassword(
            ForgotPasswordViewModel model,
            [FromServices] IEmailService emailService)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(model.Email);
                if (user == null || !await userManager.IsEmailConfirmedAsync(user))
                {
                    // Don't reveal that the user does not exist, or is not confirmed
                    return View(nameof(ForgotPasswordConfirmation));
                }

                if (!string.IsNullOrEmpty(user.ADUserName))
                {
                    // is not possible to change the password of an ad user here
                    ViewBag.isADUser = true;

                    return View(nameof(ForgotPasswordConfirmation));
                }

                var code = await userManager.GeneratePasswordResetTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                var callbackUrl = Url.Action("ResetPassword", "Account", new { userId = user.Id, code }, protocol: HttpContext.Request.Scheme);

                // send confirmation email
                await emailService.ForgotPasswordAsync(user.Email, callbackUrl ?? string.Empty);

                return View("ForgotPasswordConfirmation");
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // GET: /Account/ForgotPasswordConfirmation
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        //
        // GET: /Account/ResetPassword
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string? code = null)
        {
            if (code == null)
            {
                return View("Error");
            }

            return View(new ResetPasswordViewModel() { Code = code });
        }

        //
        // POST: /Account/ResetPassword
        [HttpPost]
        [AllowAnonymous]
        [EnableRateLimiting("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToAction(nameof(ResetPasswordConfirmation), "Account");
            }

            var code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Code));
            var result = await userManager.ResetPasswordAsync(user, code, model.Password);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(ResetPasswordConfirmation), "Account");
            }

            AddErrors(result);
            return View();
        }

        //
        // GET: /Account/ResetPasswordConfirmation
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        //
        // GET: /Account/RegistrationStatus
        [HttpGet]
        [AllowAnonymous]

        // [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult RegistrationStatus(bool confirmed = false)
        {
            signInManager.SignOutAsync();

            return View(confirmed);
        }

        //
        // GET: /Account/SendCode
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult> SendCode(string? returnUrl = null, bool rememberMe = false)
        {
            var user = await signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                return View("Error");
            }
            if (userManager.GetAuthenticatorAppEnabled(user))
            {
                // standard is authenticator app
                return RedirectToAction(nameof(VerifyAuthenticatorCode), new { returnUrl, rememberMe });
            }

            return View(new SendCodeViewModel { ReturnUrl = returnUrl ?? string.Empty, RememberMe = rememberMe });
        }

        //
        // POST: /Account/SendCode
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SendCode(SendCodeViewModel model, [FromServices] IEmailService emailService)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            model.SelectedProvider = "Email"; // here static, but cn be customized to let the user decide
            var user = await signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                return View("Error");
            }

            if (model.SelectedProvider == "Authenticator")
            {
                return RedirectToAction(nameof(VerifyAuthenticatorCode), new { model.ReturnUrl, model.RememberMe });
            }

            // Generate the token and send it
            var code = await userManager.GenerateTwoFactorTokenAsync(user, model.SelectedProvider);
            if (string.IsNullOrWhiteSpace(code))
            {
                return View("Error");
            }

            if (model.SelectedProvider == "Email")
            {
                await emailService.TwoFactorSignInAsync(user.Email, code);
            }

            return RedirectToAction(nameof(VerifyCode), new { Provider = model.SelectedProvider, model.ReturnUrl, model.RememberMe });
        }

        //
        // GET: /Account/VerifyCode
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyCode(string provider, bool rememberMe, string? returnUrl = null)
        {
            // Require that the user has already logged in via username/password or external login
            var user = await signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            return View(new VerifyCodeViewModel { Provider = provider, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }

        //
        // POST: /Account/VerifyCode
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyCode(VerifyCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // The following code protects for brute force attacks against the two factor codes.
            // If a user enters incorrect codes for a specified amount of time then the user account
            // will be locked out for a specified amount of time.
            var result = await signInManager.TwoFactorSignInAsync(model.Provider, model.Code, model.RememberMe, model.RememberBrowser);
            if (result.Succeeded)
            {
                return RedirectToLocal(model.ReturnUrl);
            }

            if (result.IsLockedOut)
            {
                Logger.LogWarning(7, "User account locked out.");
                return View("Lockout");
            }
            else
            {
                ModelState.AddModelError(string.Empty, localizer["InvalidCode"]);
                return View(model);
            }
        }

        //
        // GET: /Account/VerifyAuthenticatorCode
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyAuthenticatorCode(bool rememberMe, string? returnUrl = null)
        {
            // Require that the user has already logged in via username/password or external login
            var user = await signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                return View("Error");
            }

            return View(new VerifyAuthenticatorCodeViewModel { ReturnUrl = returnUrl ?? string.Empty, RememberMe = rememberMe });
        }

        //
        // POST: /Account/VerifyAuthenticatorCode
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyAuthenticatorCode(VerifyAuthenticatorCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // The following code protects for brute force attacks against the two factor codes.
            // If a user enters incorrect codes for a specified amount of time then the user account
            // will be locked out for a specified amount of time.
            var result = await signInManager.TwoFactorAuthenticatorSignInAsync(model.Code, model.RememberMe, model.RememberBrowser);
            if (result.Succeeded)
            {
                return RedirectToLocal(model.ReturnUrl);
            }

            if (result.IsLockedOut)
            {
                Logger.LogWarning(7, "User account locked out.");
                return View("Lockout");
            }
            else
            {
                Logger.LogWarning(7, "Invalid code.");
                this.AddNotification(localizer["InvalidCode"], NotificationType.Warning);
                return View(model);
            }
        }

        //
        // GET: /Account/UseRecoveryCode
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> UseRecoveryCode(string? returnUrl = null)
        {
            // Require that the user has already logged in via username/password or external login
            var user = await signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                return View("Error");
            }

            return View(new UseRecoveryCodeViewModel { ReturnUrl = returnUrl ?? string.Empty });
        }

        //
        // POST: /Account/UseRecoveryCode
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> UseRecoveryCode(UseRecoveryCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await signInManager.TwoFactorRecoveryCodeSignInAsync(model.Code);
            if (result.Succeeded)
            {
                return RedirectToLocal(model.ReturnUrl);
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid code.");
                this.AddNotification(localizer["InvalidCode"], NotificationType.Warning);
                return View(model);
            }
        }

        //
        // GET: /Account/AccessDenied
        [AllowAnonymous]
        public IActionResult AccessDenied() => View();

        private static string CreateRandomPassword(int length = 15)
        {
            string validChars = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*?_-";
            Random random = new();

            char[] chars = new char[length];
            for (int i = 0; i < length; i++)
            {
                chars[i] = validChars[random.Next(0, validChars.Length)];
            }

            return new string(chars);
        }

        // AJAX Create
        [HttpPost]
        [Permission(LegacyPermissions.CreateUsers)]
        public async Task<IActionResult> CreateUser(
            CreateUserViewModel model,
            [FromServices] IConfiguration configuration,
            [FromServices] IEmailService emailService)
        {
            bool isEmail = IsEmail(model.Email);
            LdapUser? ldapUser = await LdapAccountResolver.FindAsync(ldapService, model.Email);
            bool org = ldapUser is not null;

            var existingUser = isEmail
                ? await userManager.FindByEmailAsync(model.Email)
                : await userManager.FindByADUsernameAsync(model.Email);

            if (existingUser is null && ldapUser is not null)
            {
                existingUser = await userManager.FindByADUsernameAsync(ldapUser.Username);
            }

            if (existingUser is not null)
            {
                ModelState.AddModelError("Email", localizer["UserAlreadyExists"]);
            }

            // A username must resolve to an LDAP account; an email outside the
            // configured domains is handled as an external account.
            if (!org && !isEmail)
            {
                ModelState.AddModelError("Email", localizer["ValidateUsernameOrEmail"]);
            }

            if (!ModelState.IsValid)
            {
                return PartialView("_CreateUserFormPartial", model);
            }

            // the standard role only in the tenants in which the creator may create users (F25)
            var registerResult = await RegisterUser(
                model.Email,
                CreateRandomPassword(),
                org,
                string.Empty,
                configuration["StdRole"]!,
                User.GetTenantsWithAnyPermission(LegacyPermissions.CreateUsers),
                true,
                ldapUser);

            if (!registerResult.Succeeded)
            {
                AddErrors(registerResult);
                return PartialView("_CreateUserFormPartial", model);
            }

            var newUser = ldapUser is not null
                ? await userManager.FindByADUsernameAsync(ldapUser.Username)
                : isEmail
                    ? await userManager.FindByEmailAsync(model.Email)
                    : await userManager.FindByADUsernameAsync(model.Email);

            if (org)
            {
                await emailService.WelcomeManualAsync(newUser!.Email);
            }
            else
            {
                var code = await userManager.GenerateEmailConfirmationTokenAsync(newUser!);
                var encodedCode = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                var callbackUrl = Url.Action("ConfirmEmail", "Account", new { newUser!.Id, code = encodedCode }, protocol: Request.Scheme);

                await emailService.WelcomeAndComfirmManualAsync(model.Email, callbackUrl ?? string.Empty);
            }
            this.AddNotification(localizer["UserCreated"], NotificationType.Success);

            return Json(new { success = true });
        }

        private async Task<IdentityResult> RegisterUser(
            string username,
            string password,
            bool isOrganisational,
            string lang,
            string stdRole,
            IEnumerable<string> stdRoleTenantIds,
            bool manually = false,
            LdapUser? ldapUser = null)
        {
            lang = string.IsNullOrWhiteSpace(lang) ? "de" : lang;
            string? userId;
            ApplicationUser user;

            if (isOrganisational)
            {
                var userInfo = ldapUser ?? (IsEmail(username)
                    ? await ldapService.SearchUserByEmailAsync(username)
                    : await ldapService.SearchUserByUsernameAsync(username));

                if (userInfo == null)
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = localizer["possiblynoadaccount"]
                    });
                }

                if (!manually) // if not manually creatd user
                {
                    bool authenticated = await ldapService.Authenticate(userInfo.Username, password);
                    if (!authenticated)
                    {
                        return IdentityResult.Failed(new IdentityError
                        {
                            Description = localizer["AuthenticationFailure"]
                        });
                    }
                }

                user = new ApplicationUser
                {
                    UserName = userInfo.Email,
                    Email = userInfo.Email,
                    ADUserName = userInfo.Username,
                    Language = lang,
                    EmailConfirmed = true,
                    IsApproved = true
                };

                var result = await userManager.CreateAsync(user, CreateRandomPassword());
                if (!result.Succeeded)
                    return result;

                userId = await userManager.GetUserIdAsync(user);

                await personManager.AddAsync(new Domain.Models.PAP.User.Person
                {
                    Email = userInfo.Email,
                    FirstName = userInfo.FirstName,
                    LastName = userInfo.LastName,
                    TelephoneNumber = userInfo.PhoneNumber,
                    PrincipalId = userId
                });

                Logger.LogInformation(3, "User created by organisational account with password.");
            }
            else
            {
                user = new ApplicationUser
                {
                    UserName = username,
                    Email = username,
                    Language = lang,
                    IsApproved = manually
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                    return result;

                userId = await userManager.GetUserIdAsync(user);

                await personManager.AddAsync(new Domain.Models.PAP.User.Person
                {
                    Email = username,
                    PrincipalId = userId,
                    FirstName = "NN", // no name
                    LastName = username
                });

                Logger.LogInformation(3, "User created a new local account with password.");
            }

            // standard role in the given tenants
            foreach (var tenantId in stdRoleTenantIds.Distinct())
            {
                await userRoleTenantManager.AssignRoleToUserInTenantAsync(user, stdRole, tenantId);
            }

            return IdentityResult.Success;
        }

        private static bool IsEmail(string email)
        {
            var emailAttr = new EmailAddressAttribute();
            return emailAttr.IsValid(email);
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        private Task<ApplicationUser?> GetCurrentUserAsync()
        {
            return userManager.GetUserAsync(HttpContext.User);
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                return RedirectToAction(
                    actionName: "Index",
                    controllerName: "Home",
                    routeValues: new { area = "" }
                );
            }
        }
    }
}
