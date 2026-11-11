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

using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// Descriptions with HTML from an interface (FDPG) are shown as plain text as before; a button opens a dialog with
    /// the formatted text. The stored HTML is deliberately unsafe here to prove that the dialog sanitizes again.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ImportedHtmlDescriptionTests(IntegrationFixture fixture)
    {
        private const string UnsafeHtml =
            "<p>Ziel</p><ul><li>Kohorte</li></ul><table><tr><td>Zelle</td></tr></table>"
            + "<script>window.pwned=1</script><img src=x onerror=\"window.pwned=2\">"
            + "<a href=\"javascript:window.pwned=3\">Link</a>";

        private Personas P => fixture.Personas;

        /// <summary>Creates a draft of the requester with a data request; both descriptions get the given text.</summary>
        private async Task<int> CreateProjectAsync(string description)
        {
            var projectId = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Formatted {Guid.NewGuid():N}",
                P.TenantB, P.Requester.PersonId, ProjectStatus.Draft);

            using var scope = fixture.Factory.Services.CreateScope();
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;
            var project = await pap.Projects.SingleAsync(p => p.ID == projectId);
            project.Description = description;
            pap.DataRequests.Add(new DataRequest
            {
                Project = project,
                Status = RequestStatus.Requested,
                DateCreated = DateTimeOffset.UtcNow,
                DataDescription = description,
            });
            await pap.SaveChangesAsync();
            return projectId;
        }

        private static void AssertNoActiveContent(IHtmlDocument document)
        {
            Assert.DoesNotContain(document.QuerySelectorAll("script"), s => s.TextContent.Contains("pwned"));
            foreach (var element in document.QuerySelectorAll("*"))
            {
                Assert.DoesNotContain(element.Attributes, a => a.Value.Contains("pwned"));
            }
        }

        [Fact]
        public async Task HtmlDescriptions_ShowPlainText_AndAButtonForTheFormattedDialog()
        {
            var projectId = await CreateProjectAsync(UnsafeHtml);
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var document = await client.GetHtmlAsync($"/Project/Details/{projectId}");

            // as before: the stored text is shown as text (escaped), not rendered
            Assert.Contains(document.QuerySelectorAll(".formatted-text"), e => e.TextContent.Contains("<ul><li>Kohorte</li></ul>"));

            var dialogs = document.QuerySelectorAll(".formatted-text-dialog");
            Assert.Equal(2, dialogs.Length); // project description and data description
            Assert.Equal(new[] { "project_description", "data_description" },
                document.QuerySelectorAll(".formatted-text-button").Select(b => b.GetAttribute("data-pap-payload-field")).OrderByDescending(f => f));
            foreach (var dialog in dialogs)
            {
                Assert.Equal("static", dialog.GetAttribute("data-bs-backdrop"));
                Assert.Equal("false", dialog.GetAttribute("data-bs-keyboard"));
                var button = document.QuerySelector($"button[data-bs-target='#{dialog.Id}']")!;
                // usage analytics: event with the field and only the hashed project id
                Assert.Equal("pap_formatted_text_open", button.GetAttribute("data-pap-event"));
                Assert.Contains(button.GetAttribute("data-pap-payload-field"), new[] { "project_description", "data_description" });
                var hash = button.GetAttribute("data-pap-payload-project-id-hash");
                Assert.False(string.IsNullOrWhiteSpace(hash));
                Assert.NotEqual(projectId.ToString(), hash);

                var body = dialog.QuerySelector(".modal-body")!;
                Assert.NotNull(body.QuerySelector("ul > li"));
                Assert.NotNull(body.QuerySelector("table td"));
                Assert.Empty(body.QuerySelectorAll("script, img, iframe, svg"));
                Assert.Null(body.QuerySelector("a")!.GetAttribute("href"));

                // the dialog can only be closed
                Assert.All(dialog.QuerySelectorAll("button"), b => Assert.Equal("modal", b.GetAttribute("data-bs-dismiss")));
            }
            AssertNoActiveContent(document);
        }

        [Fact]
        public async Task PlainDescriptions_HaveNoFormattedDialog()
        {
            var projectId = await CreateProjectAsync("Normaler Text\nAnzahl < 5");
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var document = await client.GetHtmlAsync($"/Project/Details/{projectId}");

            Assert.Empty(document.QuerySelectorAll(".formatted-text-dialog, .formatted-text-button"));
            Assert.Contains(document.QuerySelectorAll(".formatted-text"), e => e.TextContent.Contains("Anzahl < 5"));
        }
    }
}
