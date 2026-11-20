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

using System.Text.RegularExpressions;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>The compact project list: creation date column, date cells with exact sorting, plain status text, delete button.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public partial class ProjectListUiTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}$")]
        private static partial Regex IsoDate();

        [Fact]
        public async Task ProjectList_ShowsCompactColumnsAndTheCreationDate()
        {
            var name = $"Compact list {Guid.NewGuid():N}";
            var id = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, name, P.TenantA, P.Requester.PersonId, ProjectStatus.Draft);
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var page = await client.GetHtmlAsync("/Project?filter=My");

            Assert.Equal(9, page.QuerySelectorAll("#datatable thead th").Length);
            var row = page.QuerySelector($"#datatable tr#r{id}");
            Assert.NotNull(row);
            var cells = row.QuerySelectorAll("td");
            Assert.Equal(9, cells.Length);

            // updated and created: date only, time in the tooltip, ISO value for sorting
            foreach (var date in new[] { cells[2], cells[3] })
            {
                Assert.Matches(IsoDate(), date.GetAttribute("data-order") ?? "");
                Assert.Matches(@"^\d{2}\.\d{2}\.\d{4}$", date.TextContent.Trim());
                Assert.Matches(@"^\d{2}\.\d{2}\.\d{4} \d{2}:\d{2}$", date.GetAttribute("title") ?? "");
            }

            Assert.Equal(name, cells[1].QuerySelector("span")?.GetAttribute("title"));
            Assert.Null(cells[7].QuerySelector(".badge")); // status as plain text
            Assert.NotNull(cells[8].QuerySelector("button.deletable-item svg.pap-bi"));
            Assert.Empty(page.QuerySelectorAll("#datatable i.bi, #datatable i[class^='bi-']"));
        }

        [Fact]
        public async Task CommitteeList_ShowsAnsweredOfAllVotesAndCompactDates()
        {
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var page = await client.GetHtmlAsync("/Committee?filter=All");

            var row = page.QuerySelector($"#datatable tr[data-href$='/Committee/Details/{P.CommitteeProjectA}']");
            Assert.NotNull(row);
            var cells = row.QuerySelectorAll("td");
            Assert.Matches(@"^\d+ / \d+$", cells[3].TextContent.Trim());
            Assert.Matches(@"^\d+$", cells[3].GetAttribute("data-order") ?? "");
            Assert.Matches(IsoDate(), cells[4].GetAttribute("data-order") ?? "");
            Assert.Matches(@"^\d{2}\.\d{2}\.\d{4}$", cells[4].TextContent.Trim());
        }
    }
}
