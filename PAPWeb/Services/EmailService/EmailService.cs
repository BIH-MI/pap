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

using FluentEmail.Core;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Localization;
using PAP.Domain.Models.PAP.User;
using PAP.Resources;
using PAP.Web.Controllers;
using PAP.Web.Models.ViewModels.Email;
using PAP.Web.Services.Ldap;
using PAP.Web.Shared.Person;
using PAP.Web.Shared.User;
using System.Globalization;

namespace PAP.Web.Services.EmailService
{
    public class EmailService(
        IFluentEmailFactory emailFactory,
        PersonManager personManager,
        UserManager usermanager,
        LinkGenerator linkGenerator,
        IHttpContextAccessor contextAccessor,
        IStringLocalizer<EmailResource> localizer,
        IConfiguration configuration,
        ILdapService ldapService) : IEmailService
    {
        public const string EMAILTYPEINFO = "EmailInfo";
        public const string EMAILTYPEWITHLINK = "EmailWithLink";
        public const string EMAILGENERIC = "GenericEmail";

        private IFluentEmailFactory FluentEmailFactory { get; set; } = emailFactory;
        private readonly PersonManager _personManager = personManager;
        private readonly UserManager _userManager = usermanager;
        private readonly LinkGenerator _linkGenerator = linkGenerator;
        private readonly IHttpContextAccessor _contextAccessor = contextAccessor;
        private readonly IStringLocalizer<EmailResource> _localizer = localizer;
        private readonly IConfiguration _configuration = configuration;
        private readonly ILdapService _ldapService = ldapService;

        private static async Task WithCultureAsync(string culture, Func<Task> action)
        {
            CultureInfo originalCulture = CultureInfo.CurrentCulture;
            CultureInfo originalUICulture = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentUICulture = new CultureInfo(culture);
                CultureInfo.CurrentCulture = new CultureInfo(culture);
                await action();
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
                CultureInfo.CurrentUICulture = originalUICulture;
            }
        }

        public async Task<bool> SendEmailAsync(string email, string templateName, SendEmailModel model)
        {
            if (string.IsNullOrEmpty(email)) return false;

            var user = await _userManager.FindByEmailAsync(email);
            if (user is not null)
            {
                var principal = await _personManager.GetByUserIdAsync(user.Id);
                if (user.IsLockedOutPermanent || (principal is not null && principal.PrincipalType == PrincipalType.ServicePrincipal)) return false;
            } else
            {
                // check by ad
                var usr = await ldapService.SearchUserByEmailAsync(email);
                if (usr is null) return false;
            }

            // Template & Model
            model.BaseUrl = _contextAccessor.HttpContext != null
                ? _linkGenerator.GetUriByAction(
                    _contextAccessor.HttpContext,
                    nameof(ProjectController.Index),
                    "Home",
                    values: new { area = "" }) ?? string.Empty
                : string.Empty;

            model.Salutation = _localizer["email_salutation"];
            model.FinalFooter = _localizer["general_dont_respond"];
            model.Organisation = _configuration["Organisation"]!;
            model.Year = DateTime.UtcNow.Year.ToString(CultureInfo.CurrentCulture);

            string prefix = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")?
                                .Equals("Development", StringComparison.OrdinalIgnoreCase) == true
                            ? "[PAP-TEST]" : "";

            var emailMessage = FluentEmailFactory
                .Create()
                .To(email)
                .Subject($"{prefix} {model.Subject}")
                .UsingTemplateFromFile(
                    Path.Combine(Directory.GetCurrentDirectory(), $"EmailTemplates{Path.DirectorySeparatorChar}{templateName}.cshtml"),
                    model,
                    true)
                .PlaintextAlternativeUsingTemplateFromFile(
                    Path.Combine(Directory.GetCurrentDirectory(), $"EmailTemplates{Path.DirectorySeparatorChar}{templateName}.txt"),
                    model);

            var result = await emailMessage.SendAsync();
            return result.Successful;
        }

        public async Task WelcomeAndComfirmAsync(string email, string link)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Link = link,
                    Subject = _localizer["registration_subject"],
                    LinkText = _localizer["registration_verify_email"],
                    Message = _localizer["registration_text"],
                    Header = _localizer["registration_header"]
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task WelcomeAndComfirmManualAsync(string email, string link)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Link = link,
                    Subject = _localizer["registration_subject"],
                    LinkText = _localizer["registration_verify_email"],
                    Message = _localizer["registration_text_manual"],
                    Header = _localizer["registration_header"]
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task WelcomeAsync(string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["registration_subject"],
                    Message = _localizer["registration_ad_text"],
                    Header = _localizer["registration_header"]
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task WelcomeManualAsync(string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["registration_subject"],
                    Message = _localizer["registration_ad_manual_text"],
                    Header = _localizer["registration_header"]
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task AccountApprovedAsync(string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["confirmedAccount_subject"],
                    Header = _localizer["confirmedAccount_header"],
                    Message = _localizer["confirmedAccount_message"]
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task ForgotPasswordAsync(string email, string link)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Link = link,
                    LinkText = _localizer["forgotpassword_linktext"],
                    Subject = _localizer["forgotpassword_subject"],
                    Header = _localizer["forgotpassword_header"],
                    Message = _localizer["forgotpassword_message"],
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task ConfirmEmailChangeAsync(string email, string link)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Link = link,
                    LinkText = _localizer["emailchange_verify_email"],
                    Subject = _localizer["registration_verify_email"],
                    Header = _localizer["emailchange_header"],
                    Message = _localizer["emailchange_message"],
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task InformAboutNewUserAsync(string username, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["newuser_subject"],
                    Header = _localizer["newuser_header"],
                    Message = _localizer["newuser_message", username]
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task ProjectCreatedAsync(string projectName, string publicId, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["projectcreated_subject"],
                    LinkText = _localizer["toProject"],
                    Link = await GenerateLink("Project", nameof(ProjectController.Details), new { publicId }),
                    Header = _localizer["projectcreated_header"],
                    Message = _localizer["projectcreated_message", publicId] + $"<br><br>{_localizer["projectName"]}: <I>{projectName}</I>"
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task InformCoordProjectCreatedAsync(string projectName, string publicId, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["projectcreated_subject"],
                    LinkText = _localizer["toProject"],
                    Link = await GenerateLink("Project", nameof(ProjectController.Details), new { publicId }),
                    Header = _localizer["projectcreated_header"],
                    Message = _localizer["projectcreatedcoord_message", publicId] + $"<br><br>{_localizer["projectName"]}: <I>{projectName}</I>"
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }
        
        public async Task InformInternalPIProjectCreatedAsync(string projectName, string? piName, string publicId, string email)
        {
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{piName}",
                    Subject = _localizer["projectcreated_subject"],
                    LinkText = _localizer["toProject"],
                    Link = await GenerateLink("Project", nameof(ProjectController.Details), new { publicId }),
                    Header = _localizer["projectcreated_header"],
                    Message = _localizer["projectcreatedinternalpi_message", publicId] + $"<br><br>{_localizer["projectName"]}: <I>{projectName}</I>"
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task InformPIProjectCreatedAsync(string projectName, string? piName, string publicId, string email)
        {
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{piName}",
                    Subject = _localizer["projectcreated_subject"],
                    LinkText = _localizer["toProject"],
                    Link = await GenerateLink("Project", nameof(ProjectController.Details), new { publicId }),
                    Header = _localizer["projectcreated_header"],
                    Message = _localizer["projectcreatedpi_message", publicId] + $"<br><br>{_localizer["projectName"]}: <I>{projectName}</I>"
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task ProjectEditedAsync(string projectName, string publicId, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["projectedited_subject"],
                    Header = _localizer["projectedited_header"],
                    Message = _localizer["projectedited_message", publicId] + $"<br><br>{_localizer["projectName"]}: <I>{projectName}</I>"
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task InformCoordProjectEditedAsync(string projectName, string publicId, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["projectedited_subject"],
                    LinkText = _localizer["toProject"],
                    Link = await GenerateLink("Project", nameof(ProjectController.Details), new { publicId }),
                    Header = _localizer["projectedited_header"],
                    Message = _localizer["projecteditedcoord_message", publicId] + $"<br><br>{_localizer["projectName"]}: <I>{projectName}</I>"
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task ProjectStatusChangedAsync(string projectName, string status, string publicId, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["projectstatuschanged_subject"],
                    LinkText = _localizer["toProject"],
                    Link = await GenerateLink("Project", nameof(ProjectController.Details), new { publicId }),
                    Header = _localizer["projectstatuschanged_header"],
                    Message = _localizer["projectstatuschanged_message", publicId, status] + $"<br><br>{_localizer["projectName"]}: <I>{projectName}</I>"
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task InviteCoordinatorProjectAsync(string projectName, string publicId, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["invitecoordinatorproject_subject", publicId],
                    LinkText = _localizer["toProject"],
                    Link = await GenerateLink("Project", nameof(ProjectController.Details), new { publicId }),
                    Header = _localizer["invitecoordinatorproject_header"],
                    Message = _localizer["invitecoordinatorproject_message", publicId, _localizer["projectName"], projectName]
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task InviteCommitteeAsync(string projectName, string publicId, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["invitecommittee_subject"],
                    LinkText = _localizer["toProject"],
                    Link = await GenerateLink("Committee", nameof(ProjectController.Details), new { publicId }),
                    Header = _localizer["invitecommittee_header"],
                    Message = _localizer["invitecommittee_message", publicId] + $"<br><br>{_localizer["projectName"]}: <I>{projectName}</I>"
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task InformCommitteeProjectCorrectionAsync(string projectName, string publicId, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["informcommittee_subject"],
                    Header = _localizer["informcommittee_header"],
                    Message = _localizer["informcommittee_message", publicId] + $"<br><br>{_localizer["projectName"]}: <I>{projectName}</I>"
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task CommitteeVotedAsync(string projectName, string publicId, string committeName, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["committeevoted_subject"],
                    LinkText = _localizer["toProject"],
                    Link = await GenerateLink("Committee", nameof(ProjectController.Details), new { publicId }),
                    Header = _localizer["committeevoted_header"],
                    Message = _localizer["committeevoted_message", publicId, committeName] + $"<br><br>{_localizer["projectName"]}: <I>{projectName}</I>"
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }
        public async Task MentionedCommitteeAsync(string projectName, string publicId, string mentioner, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
                {
                    var model = new SendEmailModel()
                    {
                        Fullname = $"{person?.FirstName} {person?.LastName}",
                        Subject = _localizer["committeementioned_subject"],
                        Header = _localizer["committeementioned_header"],
                        Message = _localizer["committeementioned_message", publicId, mentioner] + $"<br><br>{_localizer["projectName"]}: <I>{projectName}</I>",
                        LinkText = _localizer["toProject"],
                        Link = await GenerateLink("Committee", nameof(ProjectController.Details), new { publicId }),
                    };
                    await SendEmailAsync(email, EMAILGENERIC, model);
                });
        }

        public async Task AllCommitteeVotedAsync(string projectName, string publicId, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["allcommitteevoted_subject"],
                    Header = _localizer["allcommitteevoted_header"],
                    Message = _localizer["allcommitteevoted_message", publicId] + $"<br><br>{_localizer["projectName"]}: <I>{projectName}</I>"
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task RemindCommitteeAsync(string projectName, string publicId, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["remindcommittee_subject"],
                    LinkText = _localizer["toProject"],
                    Link = await GenerateLink("Committee", nameof(ProjectController.Details), new { publicId }),
                    Header = _localizer["remindcommittee_header"],
                    Message = _localizer["remindcommittee_message"] + $"<br><br>{_localizer["projectName"]}: <I>{projectName}</I>"
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task ProjectChangeNeededAsync(string projectName, string publicId, string reason, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["projectchangeneeded_subject", publicId],
                    Header = _localizer["projectchangeneeded_header"],
                    Message = string.Format("{0}\n{1}: {2}", _localizer["projectchangeneeded_message", publicId], _localizer["justification"], reason)
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task ProjectRejectedAsync(string projectName, string publicId, string reason, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["projectrejected_subject"],
                    Header = _localizer["projectrejected_header"],
                    Message = string.Format("{0}\n{1}: {2}", _localizer["projectrejected_message", publicId], _localizer["justification"], reason)
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task ProjectReopenedAsync(string projectName, string publicId, string email)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["projectreopened_subject"],
                    Header = _localizer["projectreopened_header"],
                    Message = _localizer["projectreopened_message", publicId] + $"<br><br>{_localizer["projectName"]}: <I>{projectName}</I>"
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        public async Task TwoFactorSignInAsync(string email, string link)
        {
            var person = await _personManager.GetByEmailAsync(email);
            var emailCulture = await _userManager.GetPrefferredLanguageAsync(email);

            await WithCultureAsync(emailCulture, async () =>
            {
                var model = new SendEmailModel()
                {
                    Fullname = $"{person?.FirstName} {person?.LastName}",
                    Subject = _localizer["twofactorsignin_subject"],
                    Header = _localizer["twofactorsignin_header"],
                    Message = _localizer["twofactorsignin_message", link],
                };
                await SendEmailAsync(email, EMAILGENERIC, model);
            });
        }

        private async Task<string> GenerateLink(string controller, string action, object? values)
        {
            var httpContext = _contextAccessor.HttpContext;

            if (httpContext is not null)
            {
                var uri = _linkGenerator.GetUriByAction(
                    httpContext,
                    action: action,
                    controller: controller,
                    scheme: "https",
                    values: values);

                if (!string.IsNullOrWhiteSpace(uri))
                {
                    return uri;
                }
            }

            // configured public base url
            var baseUrl = _configuration["PublicBaseUrl"] ?? "https://pap.de";

            var path = _linkGenerator.GetPathByAction(
                action: action,
                controller: controller,
                values: values);

            if (string.IsNullOrWhiteSpace(path))
            {
                throw new InvalidOperationException("Could not generate project details path.");
            }

            return $"{baseUrl.TrimEnd('/')}/{path.TrimStart('/')}";
        }
    }
}