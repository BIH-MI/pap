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
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using PAP.Web.Services.BackgroundServices;
using PAP.Web.Services.EmailService;
using PAP.Web.Services.Ldap;
using PAP.Web.Services.Worker;

namespace PAP.Web.Test.Integration.Infrastructure
{
    /// <summary>
    /// PAPWeb host with the real middleware, policies, filters and EF query filters.
    /// Only external systems (mail, LDAP, staging import timer) are replaced.
    /// </summary>
    public class PapWebFactory(string dbHost, int dbPort, string dbUser, string dbPassword, string environment = "Testing")
        : WebApplicationFactory<Program>
    {
        public const string AdminEmail = "admin@pap.test";
        public const string AdminPassword = "Admin123$test";
        public const string StdRole = "Requester";

        public RecordingEmailService Emails { get; } = new();
        public FakeWorkerAdminClient Worker { get; } = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(environment);

            string Cs(string db) => $"Host={dbHost};Port={dbPort};Database={db}";
            builder.UseSetting("ConnectionStrings:IdentityContext.Core", Cs("Identity_Test"));
            builder.UseSetting("ConnectionStrings:PAPContext.Core", Cs("PAP_Test"));
            builder.UseSetting("ConnectionStrings:StagingContext.Core", Cs("Staging_Test"));
            builder.UseSetting("DbUsername", dbUser);
            builder.UseSetting("DbPassword", dbPassword);

            builder.UseSetting("AdminEmailAdress", AdminEmail);
            builder.UseSetting("InitialAdminPassword", AdminPassword);
            builder.UseSetting("StdRole", StdRole);
            builder.UseSetting("Hashing:Salt", "JkYsYRxMREr+xt3Wm4PH3ulQxUnY/y4c7R38Jx9pC2w=");
            builder.UseSetting("StagingConsumer:Enabled", "false");
            builder.UseSetting("EMailSettings:UsePickupDirectory", "true");
            builder.UseSetting("HostValidation:AdditionalAllowedHosts:0", "localhost");
            builder.UseSetting("RateLimiting:GlobalPermitLimit", "100000");

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IEmailService>();
                services.AddSingleton<IEmailService>(Emails);

                services.RemoveAll<IWorkerAdminClient>();
                services.AddSingleton<IWorkerAdminClient>(Worker);

                services.RemoveAll<ILdapService>();
                services.AddScoped<ILdapService, FakeLdapService>();

                // no timer driven import during tests; the consumer is called explicitly where needed
                var hosted = services.Where(d => d.ServiceType == typeof(IHostedService)
                    && d.ImplementationType == typeof(StagingProposalConsumerHostedService)).ToList();
                foreach (var d in hosted)
                    services.Remove(d);

                services.AddAuthentication()
                    .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { })
                    .AddPolicyScheme(TestAuthHandler.SelectorScheme, TestAuthHandler.SelectorScheme, o =>
                        o.ForwardDefaultSelector = ctx => ctx.Request.Headers.ContainsKey(TestAuthHandler.UserHeader)
                            ? TestAuthHandler.SchemeName
                            : IdentityConstants.ApplicationScheme);

                services.PostConfigure<AuthenticationOptions>(o =>
                {
                    o.DefaultScheme = TestAuthHandler.SelectorScheme;
                    o.DefaultAuthenticateScheme = TestAuthHandler.SelectorScheme;
                    o.DefaultChallengeScheme = TestAuthHandler.SelectorScheme;
                    o.DefaultForbidScheme = TestAuthHandler.SelectorScheme;
                    o.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
                });
            });
        }

        /// <summary>Client without automatic redirects; https because the cookies require a secure channel.</summary>
        public HttpClient CreateClientFor(string? userId)
        {
            var client = CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                BaseAddress = new Uri("https://localhost"),
                HandleCookies = true
            });

            if (userId is not null)
                client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, userId);

            return client;
        }
    }
}
