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

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Resources;
using PAP.Web.Shared.User;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// E-mail addresses are unique over all tenants. Changing the own address to one of an account in another
    /// tenant gives a clear message instead of a server error.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class EmailChangeTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private string ExpectedMessage()
        {
            var culture = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentUICulture = new CultureInfo("de");
                using var scope = fixture.Factory.Services.CreateScope();
                return IdentityMessages.EmailAlreadyInUse(scope.ServiceProvider.GetRequiredService<IStringLocalizer<Resource>>());
            }
            finally
            {
                CultureInfo.CurrentUICulture = culture;
            }
        }

        [Fact]
        public async Task ChangeToAddressOfAccountInOtherTenant_ShowsMessageAndSendsNoConfirmation()
        {
            var user = await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"change-{Guid.NewGuid():N}@pap.test",
                (PersonaSeeder.RoleRequester, P.TenantA));
            using var client = fixture.Factory.CreateClientFor(user.UserId);

            // the coordinator of tenant B is not visible for a user of tenant A
            var response = await client.PostFormAsync("/Identity/Manage/ChangeEmail", "/Identity/Manage",
                [new("email", P.CoordinatorB.Email)]);
            var page = await (await client.GetAsync("/Identity/Manage")).Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.DoesNotContain(fixture.Factory.Emails.SentTo(user.Email), m => m.Kind == "ConfirmEmailChangeAsync");
            Assert.Contains(JavaScriptEncoder.Default.Encode(ExpectedMessage()), page);
        }

        [Fact]
        public async Task ConfirmationLink_ForAddressTakenInTheMeantime_ShowsMessage()
        {
            var user = await PersonaSeeder.CreateTestUserAsync(fixture.Factory.Services, $"confirm-{Guid.NewGuid():N}@pap.test",
                (PersonaSeeder.RoleRequester, P.TenantA));
            string code;
            using (var scope = fixture.Factory.Services.CreateScope())
            {
                scope.ServiceProvider.GetRequiredService<IdentityContext>().DisableTenantFilter = true;
                var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var entity = (await users.FindByIdAsync(user.UserId))!;
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(await users.GenerateChangeEmailTokenAsync(entity, P.CoordinatorB.Email)));
            }
            using var client = fixture.Factory.CreateClientFor(null);

            var response = await client.GetAsync(
                $"/Identity/Account/ConfirmChangedEmail?userId={user.UserId}&newemail={Uri.EscapeDataString(P.CoordinatorB.Email)}&code={code}");
            var page = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains(JavaScriptEncoder.Default.Encode(ExpectedMessage()), page);
        }
    }
}
