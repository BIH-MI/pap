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

using System.Net;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// Central handling of failed AJAX requests (site.js): with a cookie session, AJAX requests get the status
    /// code (401/403) instead of a redirect to an HTML page, and every page provides the texts for the message.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class AjaxErrorHandlingTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private async Task<HttpClient> LoginAsync(string email)
        {
            var client = fixture.Factory.CreateClientFor(null);
            await client.PostFormAsync("/Identity/Account/Login", "/Identity/Account/Login",
                [new("Email", email), new("Password", PersonaSeeder.Password), new("IsLogin", "true")]);
            return client;
        }

        private static HttpRequestMessage Ajax(HttpMethod method, string url)
        {
            var request = new HttpRequestMessage(method, url);
            request.Headers.Add("X-Requested-With", "XMLHttpRequest");
            return request;
        }

        [Fact]
        public async Task ForbiddenAjaxRequest_WithCookieSession_Returns403InsteadOfRedirect()
        {
            using var client = await LoginAsync(P.CommitteeMemberA.Email);

            // a committee member is not a coordinator of the project: represented vote form is forbidden
            var response = await client.SendAsync(Ajax(HttpMethod.Get,
                $"/Committee/SecondaryVoteForm?id={P.CommitteeProjectA}&personId={P.CommitteeMemberA.PersonId}"));

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task AjaxRequest_WithoutSession_Returns401InsteadOfRedirect()
        {
            using var client = fixture.Factory.CreateClientFor(null);

            var response = await client.SendAsync(Ajax(HttpMethod.Get, "/Project"));

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Pages_ProvideTextsForTheCentralHandler()
        {
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var html = await (await client.GetAsync("/Project")).Content.ReadAsStringAsync();

            Assert.Contains("ajaxErrors:", html);
            Assert.Contains("\"forbidden\":", html);
            Assert.Contains("\"sessionExpired\":", html);
        }
    }
}
