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
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.User;
using PAP.Resources;
using PAP.Web.Areas.Identity.Models.ManageViewModels;
using PAP.Web.Extensions;
using PAP.Web.Services.EmailService;
using PAP.Web.Shared.Authentication;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Person;
using PAP.Web.Shared.User;
using System.Text;
using System.Text.Encodings.Web;

namespace PAP.Web.Areas.Identity.Controllers
{
    [Area("Identity")]
    public class ManageController(
    UserManager userManager,
    PersonManager personManager,
    ApplicationSignInManager signInManager,
    IStringLocalizer<Resource> localizer,
    UrlEncoder urlEncoder,
    ILogger<ManageController> logger) : BaseController<ManageController>(logger)
    {
        private readonly UserManager _userManager = userManager;
        private readonly PersonManager _personManager = personManager;
        private readonly ApplicationSignInManager _signInManager = signInManager;
        private readonly IStringLocalizer<Resource> _localizer = localizer;
        private readonly UrlEncoder _urlEncoder = urlEncoder;

        private const string AuthenticatorUriFormat = "otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6";
        private const string RecoveryCodesKey = nameof(RecoveryCodesKey);

        //
        // GET: /Manage/Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();
            ArgumentNullException.ThrowIfNull(nameof(user));

            var model = new IndexViewModel
            {
                Email = user!.Email,
                Masterdata = new MasterdataViewModel()
                {
                    PhoneNumber = (await _userManager.GetPhoneNumberAsync(user))!
                },
                UserRoleTenants = user.UserRoleTenants
                    .GroupBy(r => r.Tenant.Name)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(r => r.Role.Name)
                              .Where(n => n != null)
                              .Cast<string>()
                              .Distinct()
                              .ToArray()
                    ),

                TwoFactor = await _userManager.GetTwoFactorEnabledAsync(user),
                AuthenticatorApp = user.TwoFactorMethod is not null && user.TwoFactorMethod == TwoFactorMethod.AUTHENTICATORAPP,
                HasAuthenticator = await _userManager.GetAuthenticatorKeyAsync(user) != null,
                RecoveryCodesLeft = await _userManager.CountRecoveryCodesAsync(user)
            };
            await LoadSharedKeyAndQrCodeUriAsync(user, model);

            var person = await _personManager.GetByUserIdAsync(user.Id);
            if (person != null)
            {
                model.Masterdata.Firstname = person.FirstName;
                model.Masterdata.Lastname = person.LastName;
                model.Masterdata.Title = person.AcademicTitle;
            }

            return View(model);
        }

        // POST: /Manage/EnableTwoFactorAuthentication
        [HttpPost]

        public async Task<IActionResult> EnableTwoFactorAuthentication()
        {
            var user = await GetCurrentUserAsync();
            if (user != null)
            {
                await _userManager.SetTwoFactorEnabledAsync(user, true);
                await _signInManager.SignInAsync(user, isPersistent: false);
                Logger.LogInformation(1, "User enabled two-factor authentication.");
            }

            return RedirectToAction(nameof(Index), "Manage");
        }

        //
        // POST: /Manage/DisableTwoFactorAuthentication
        [HttpPost]

        public async Task<IActionResult> DisableTwoFactorAuthentication()
        {
            var user = await GetCurrentUserAsync();
            if (user != null)
            {
                await _userManager.SetTwoFactorEnabledAsync(user, false);
                await _signInManager.SignInAsync(user, isPersistent: false);
                Logger.LogInformation(2, "User disabled two-factor authentication.");
            }

            return RedirectToAction(nameof(Index), "Manage");
        }

        //
        // POST: /Manage/TwoFactorAuth
        [HttpPost]
        public async Task<IActionResult> TwoFactorAuth(bool twoFactor, bool authenticatorApp)
        {
            var user = await GetCurrentUserAsync();
            if (user != null)
            {
                await _userManager.SetTwoFactorEnabledAsync(user, twoFactor);
                if (twoFactor) await _userManager.SetAuthenticatorAppEnabledAsync(user, authenticatorApp);

                await _signInManager.SignInAsync(user, isPersistent: false);

                if (twoFactor) Logger.LogInformation(2, "User enabled two-factor authentication.");
                else Logger.LogInformation(2, "User disabled two-factor authentication.");

                if (authenticatorApp) Logger.LogInformation(2, "User enabled standard two-factor authentication via authenticatorApp.");
                else Logger.LogInformation(2, "User disabled standard two-factor authentication via authenticatorApp.");
                this.AddNotification(_localizer["TwoFactorChanged"], NotificationType.Success);

                return RedirectToAction(nameof(Index), "Manage");
            }

            this.AddNotification(_localizer["NoChanges"], NotificationType.Info);
            return RedirectToAction(nameof(Index), "Manage");
        }


        [HttpPost]
        public async Task<IActionResult> EnableAuthenticator(IndexViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Json(new { success = false, responseText = $"Unable to load user with ID '{_userManager.GetUserId(User)}'." });
            }

            ModelState.Remove(nameof(IndexViewModel.Email));
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, responseText = "Modelstate is invalid." });
            }

            // Strip spaces and hypens
            var verificationCode = model.Code.Replace(" ", string.Empty).Replace("-", string.Empty);

            var is2faTokenValid = await _userManager.VerifyTwoFactorTokenAsync(
                user, _userManager.Options.Tokens.AuthenticatorTokenProvider, verificationCode);

            if (!is2faTokenValid)
            {
                return Json(new { success = false, responseText = "Verification code is invalid." });
            }

            //await _userManager.SetTwoFactorEnabledAsync(user, true);
            Logger.LogInformation("User with ID {UserId} has enabled 2FA with an authenticator app.", user.Id);

            var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);

            return PartialView("_DisplayRecoveryCodes", recoveryCodes);
        }



        //
        // GET: /Manage/ChangePassword
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        //
        // POST: /Manage/ChangePassword
        [HttpPost]

        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel password)
        {
            if (!ModelState.IsValid)
            {
                this.AddNotification(_localizer["DataNotValid"], NotificationType.Warning);
                return RedirectToAction(nameof(Index));
            }

            var user = await GetCurrentUserAsync();
            if (user != null)
            {
                var result = await _userManager.ChangePasswordAsync(user, password.OldPassword, password.NewPassword);
                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    this.AddNotification(_localizer["PasswordChanged"], NotificationType.Success);
                    Logger.LogInformation(3, "User changed their password successfully.");

                    return RedirectToAction(nameof(Index));
                }

                this.AddNotification(_localizer["DataNotValid"], NotificationType.Warning);
                return RedirectToAction(nameof(Index));
            }

            this.AddNotification(_localizer["NoChanges"], NotificationType.Info);
            return RedirectToAction(nameof(Index));
        }

        //
        // POST: /Manage/ChangePassword
        [HttpPost]
        public async Task<IActionResult> ChangeEmail(string email,
            [FromServices] IEmailService emailService,
            [FromServices] IdentityContext identityContext)
        {
            if (!ModelState.IsValid)
            {
                this.AddNotification(_localizer["DataNotValid"], NotificationType.Warning);
                return RedirectToAction(nameof(Index));
            }

            var user = await GetCurrentUserAsync();
            if (user != null)
            {
                if (string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
                {
                    this.AddNotification(_localizer["NoChanges"], NotificationType.Info);
                    return RedirectToAction(nameof(Index));
                }

                // e-mail addresses are unique over all tenants, so the check must not be limited by the tenant filter
                ApplicationUser? existing;
                using (identityContext.BeginTenantFreeLookup())
                {
                    existing = await _userManager.FindByEmailAsync(email);
                }

                if (existing is not null && existing.Id != user.Id)
                {
                    this.AddNotification(IdentityMessages.EmailAlreadyInUse(_localizer), NotificationType.Warning);
                    Logger.LogInformation(3, "User wanted to change their email to an address that is already in use.");
                    return RedirectToAction(nameof(Index));
                }

                var code = await _userManager.GenerateChangeEmailTokenAsync(user, email);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                var callbackUrl = Url.Action("ConfirmChangedEmail", "Account", new
                {
                    userId = user.Id,
                    newemail = email,
                    code
                }, protocol: HttpContext.Request.Scheme);

                /// send confirmation email
                await emailService.ConfirmEmailChangeAsync(user.Email, callbackUrl ?? string.Empty);

                this.AddNotification(_localizer["EmailConfirm"], NotificationType.Info);

                Logger.LogInformation(3, "User wants to change their email, confirmation request sent.");

                return RedirectToAction(nameof(Index));
            }

            this.AddNotification(_localizer["NoChanges"], NotificationType.Info);

            return RedirectToAction(nameof(Index));
        }

        //
        // POST: /Manage/ChangePassword
        [HttpPost]

        public async Task<IActionResult> ChangeMasterdata(MasterdataViewModel masterdata)
        {
            if (!ModelState.IsValid)
            {
                this.AddNotification(_localizer["DataNotValid"], NotificationType.Warning);
                return RedirectToAction(nameof(Index));
            }

            var user = await GetCurrentUserAsync();
            if (user != null)
            {
                if (user.PhoneNumber != masterdata.PhoneNumber)
                {
                    var result = await _userManager.SetPhoneNumberAsync(user, masterdata.PhoneNumber);
                    if (result.Succeeded)
                    {
                        await _personManager.ChangePhoneNumberByUserIdAsync(user.Id, masterdata.PhoneNumber);
                        Logger.LogInformation(3, "User changed their phonenumber successfully.");

                        this.AddNotification(_localizer["TelephoneChanged"], NotificationType.Success);
                    }
                }

                var person = await _personManager.GetByUserIdAsync(user.Id);

                if (person != null)
                {
                    if (!person.AcademicTitle.Equals(masterdata.Title))
                    {
                        bool parseResult = Enum.TryParse(masterdata.Title.ToString(), out AcademicTitle title);
                        person.AcademicTitle = parseResult ? title : AcademicTitle.None;

                        this.AddNotification(_localizer["TitleChanged"], NotificationType.Success);
                    }

                    if (!person.FirstName.Equals(masterdata.Firstname) || !person.LastName.Equals(masterdata.Lastname))
                    {
                        person.FirstName = masterdata.Firstname;
                        person.LastName = masterdata.Lastname;

                        this.AddNotification(_localizer["NameChanged"], NotificationType.Success);
                    }

                    await _personManager.UpdateAsync(person);
                    Logger.LogInformation(3, "User changed their masterdata successfully.");
                }

                return RedirectToAction(nameof(Index));
            }

            this.AddNotification(_localizer["NoChanges"], NotificationType.Info);
            return RedirectToAction(nameof(Index));
        }

        //
        // GET: /Manage/SetPassword
        [HttpGet]
        public IActionResult SetPassword()
        {
            return View();
        }

        //
        // POST: /Manage/SetPassword
        [HttpPost]

        public async Task<IActionResult> SetPassword(SetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await GetCurrentUserAsync();
            if (user != null)
            {
                var result = await _userManager.AddPasswordAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction(nameof(Index));
                }

                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }



        #region Helpers

        private Task<ApplicationUser?> GetCurrentUserAsync()
        {
            return _userManager.GetUserAsync(HttpContext.User);
        }
        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        private string FormatKey(string unformattedKey)
        {
            var result = new StringBuilder();
            int currentPosition = 0;
            while (currentPosition + 4 < unformattedKey.Length)
            {
                result.Append(unformattedKey.Substring(currentPosition, 4)).Append(" ");
                currentPosition += 4;
            }
            if (currentPosition < unformattedKey.Length)
            {
                result.Append(unformattedKey.Substring(currentPosition));
            }

            return result.ToString().ToLowerInvariant();
        }

        private string GenerateQrCodeUri(string email, string unformattedKey)
        {
            return string.Format(
                AuthenticatorUriFormat,
                _urlEncoder.Encode("Projektanfrageportal"),
                _urlEncoder.Encode(email),
                unformattedKey);
        }

        private async Task LoadSharedKeyAndQrCodeUriAsync(ApplicationUser user, IndexViewModel model)
        {
            var unformattedKey = await _userManager.GetAuthenticatorKeyAsync(user);
            if (string.IsNullOrEmpty(unformattedKey))
            {
                await _userManager.ResetAuthenticatorKeyAsync(user);
                unformattedKey = await _userManager.GetAuthenticatorKeyAsync(user);
            }

            model.SharedKey = FormatKey(unformattedKey);
            model.AuthenticatorUri = GenerateQrCodeUri(user.Email, unformattedKey);
        }

        #endregion
    }
}