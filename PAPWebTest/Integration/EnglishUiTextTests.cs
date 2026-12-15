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

using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Shared.Tenant;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>Visible texts that were written into the views in German follow the language of the user.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class EnglishUiTextTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private async Task<(string Html, IHtmlDocument Page)> GetAsync(string userId, string url, string culture)
        {
            using var client = fixture.Factory.CreateClientFor(userId);
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("Cookie", $".AspNetCore.Culture=c%3D{culture}%7Cuic%3D{culture}");
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync();
            return (html, new HtmlParser().ParseDocument(html));
        }

        [Fact]
        public async Task CommitteeAssignment_InEnglish_HasNoGermanDialogTexts()
        {
            var projectId = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Texts {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, ProjectStatus.Review, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId);

            var (html, page) = await GetAsync(P.CoordinatorA1.UserId, $"/Committee/Assign/{projectId}", "en");

            Assert.Equal("en", page.DocumentElement.GetAttribute("lang"));
            foreach (var german in new[] { "Neue Mitgliederliste speichern", "Listenname", "Mitglieder auswählen", "Gruppe löschen",
                         "Soll diese Gruppe wirklich gelöscht werden?", "Mitgliederliste bearbeiten", ">Abbrechen<", ">Speichern<", "'Fehler'" })
                Assert.DoesNotContain(german, html);
            Assert.Contains("Save new member list", html);
            Assert.Contains("List name", html);
        }

        [Theory]
        [InlineData("de", "Dateien auswählen", "Keine Datei ausgewählt")]
        [InlineData("en", "Choose files", "No file selected")]
        public async Task UploadFields_UseTheTextsOfPap(string culture, string choose, string none)
        {
            var (html, page) = await GetAsync(P.Requester.UserId, $"/Project/Create?module={TenantManager.TENANT_BIOBANK}", culture);

            // the browser's own labels are replaced by a button and a status text from the resources
            Assert.All(page.QuerySelectorAll("input[type=file][name='DescriptionFiles'], input[type=file][name='EthicsCommitteeFiles']"),
                input => Assert.Contains("pap-file-input", input.ClassList));
            // the texts reach the script as JSON, where umlauts are escaped (ä)
            var texts = System.Text.RegularExpressions.Regex.Unescape(html);
            Assert.Contains(choose, texts);
            Assert.Contains(none, texts);
        }
    }
}
