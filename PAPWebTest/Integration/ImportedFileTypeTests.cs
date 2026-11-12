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
using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>
    /// Proposal PDF, feasibility query and data set description of the FDPG import: own rows in the details, visible
    /// like request documents, never deletable.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ImportedFileTypeTests(IntegrationFixture fixture)
    {
        private Personas P => fixture.Personas;

        private Task<int> FileAsync(int projectId, FileType type) =>
            PersonaSeeder.CreateFileAsync(fixture.Factory.Services, projectId, type, P.Requester.PersonId);

        private async Task<int> ImportedProjectAsync(ProjectStatus status, bool assigned)
        {
            var projectId = assigned
                ? await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Imported {Guid.NewGuid():N}", P.TenantA,
                    P.Requester.PersonId, status, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId, [P.CommitteeMemberA.PersonId])
                : await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Imported {Guid.NewGuid():N}", P.TenantA,
                    P.Requester.PersonId, status);
            foreach (var type in new[] { FileType.ProposalPdf, FileType.FeasibilityQuery, FileType.DataRequestDescription })
                await FileAsync(projectId, type);
            return projectId;
        }

        private async Task<bool> FileExistsAsync(int id)
        {
            using var scope = fixture.Factory.Services.CreateScope();
            var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
            pap.DisableTenantFilter = true;
            return await pap.Files.AnyAsync(f => f.ID == id);
        }

        private static IEnumerable<IElement> LinksTo(IDocument document, string fileName) =>
            document.QuerySelectorAll("a").Where(a => a.TextContent.Trim() == fileName);

        [Fact]
        public async Task Details_ShowsImportedFilesInOwnRows_NotAsDescriptionFiles()
        {
            var projectId = await ImportedProjectAsync(ProjectStatus.Review, assigned: true);
            await FileAsync(projectId, FileType.ProjectDescription);
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var document = await client.GetHtmlAsync($"/Project/Details/{projectId}");

            var rows = document.QuerySelectorAll("tr.imported-file");
            Assert.Equal(3, rows.Length);
            foreach (var name in new[] { "ProposalPdf.txt", "FeasibilityQuery.txt", "DataRequestDescription.txt" })
            {
                // exactly once, in its own row (not again under the description files)
                var link = Assert.Single(LinksTo(document, name));
                Assert.NotNull(link.Closest("tr.imported-file"));
            }
            Assert.Null(Assert.Single(LinksTo(document, "ProjectDescription.txt")).Closest("tr.imported-file"));
        }

        [Fact]
        public async Task ManualProject_HasNoImportedRows()
        {
            var projectId = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Manual {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, ProjectStatus.Draft);
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var document = await client.GetHtmlAsync($"/Project/Details/{projectId}");

            Assert.Empty(document.QuerySelectorAll("tr.imported-file"));
        }

        [Theory]
        [InlineData(FileType.ProposalPdf)]
        [InlineData(FileType.FeasibilityQuery)]
        [InlineData(FileType.DataRequestDescription)]
        public async Task RequesterAndCommittee_DownloadImportedFiles(FileType type)
        {
            var projectId = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Imported {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, ProjectStatus.InCommittee, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId, [P.CommitteeMemberA.PersonId]);
            var fileId = await FileAsync(projectId, type);

            foreach (var userId in new[] { P.Requester.UserId, P.CommitteeMemberA.UserId, P.CoordinatorA1.UserId })
            {
                using var client = fixture.Factory.CreateClientFor(userId);
                Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/File/Show/{fileId}")).StatusCode);
            }
        }

        [Theory]
        [InlineData(FileType.ProposalPdf)]
        [InlineData(FileType.FeasibilityQuery)]
        [InlineData(FileType.DataRequestDescription)]
        public async Task Coordinator_CannotDeleteImportedFiles(FileType type)
        {
            var projectId = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Imported {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, ProjectStatus.Review, P.CoordinatorA1.PersonId, P.CoordinatorA2.PersonId);
            var fileId = await FileAsync(projectId, type);
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var response = await client.PostFormAsync($"/File/Delete/{fileId}", "/Project", []);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.True(await FileExistsAsync(fileId));
        }

        [Fact]
        public async Task AttachmentsPage_ListsFeasibilityAndDataSetDescription_WithoutDelete()
        {
            var projectId = await ImportedProjectAsync(ProjectStatus.Review, assigned: true);
            using var client = fixture.Factory.CreateClientFor(P.CoordinatorA1.UserId);

            var document = await client.GetHtmlAsync($"/Project/Attachments/{projectId}");

            var rows = document.QuerySelectorAll("tr.imported-attachment");
            Assert.Equal(new[] { "FeasibilityQuery.txt", "DataRequestDescription.txt" },
                rows.Select(r => r.QuerySelector("a")!.TextContent.Trim()));
            Assert.All(rows, r => Assert.Null(r.QuerySelector(".deleterow")));
            Assert.Empty(LinksTo(document, "ProposalPdf.txt"));
        }

        [Fact]
        public async Task Edit_ShowsProposalPdfReadOnly_KeepsIt_AndCountsItAsDescriptionFile()
        {
            var projectId = await ImportedProjectAsync(ProjectStatus.Draft, assigned: false);
            int pdfId;
            using (var scope = fixture.Factory.Services.CreateScope())
            {
                var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
                pap.DisableTenantFilter = true;
                var project = await pap.Projects.Include(p => p.Files).SingleAsync(p => p.ID == projectId);
                project.Description = null; // the PDF alone satisfies "description as text or file"
                pdfId = project.Files.Single(f => f.FileType == FileType.ProposalPdf).ID;
                await pap.SaveChangesAsync();
            }
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);

            var page = await client.GetHtmlAsync($"/Project/Edit/{projectId}");

            var label = Assert.Single(page.QuerySelectorAll(".filediv .filename"), l => l.TextContent == "ProposalPdf.txt");
            Assert.Null(label.Closest("h6")!.QuerySelector(".bi-x")); // no remove button
            Assert.Equal("1", (page.QuerySelector("input[name='DescriptionFileNamesCount']") as IHtmlInputElement)!.Value);
            Assert.Empty(page.QuerySelectorAll("input[name^='DescriptionFileNames[']"));

            // post the form as rendered: the proposal PDF is not part of it and must stay
            var form = (IHtmlFormElement)page.QuerySelector("input[name='DescriptionFileNamesCount']")!.Closest("form")!;
            var response = await client.PostAsync($"/Project/Edit/{projectId}", new FormUrlEncodedContent(FormFields(form).ToList()));

            Assert.True(await FileExistsAsync(pdfId));
            if (response.StatusCode == HttpStatusCode.OK)
            {
                // the form came back for another field: the description rule must not be the reason
                var result = new AngleSharp.Html.Parser.HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync());
                Assert.All(result.QuerySelectorAll("[data-valmsg-for='DescriptionFiles']"), e => Assert.Equal("", e.TextContent.Trim()));
            }
            else
            {
                Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            }
        }

        [Fact]
        public async Task Edit_IgnoresAForgedProposalPdfName()
        {
            var projectId = await PersonaSeeder.CreateProjectAsync(fixture.Factory.Services, $"Manual {Guid.NewGuid():N}", P.TenantA,
                P.Requester.PersonId, ProjectStatus.Draft);
            using (var scope = fixture.Factory.Services.CreateScope())
            {
                var pap = scope.ServiceProvider.GetRequiredService<PAPContext>();
                pap.DisableTenantFilter = true;
                (await pap.Projects.SingleAsync(p => p.ID == projectId)).Description = null;
                await pap.SaveChangesAsync();
            }
            using var client = fixture.Factory.CreateClientFor(P.Requester.UserId);
            var page = await client.GetHtmlAsync($"/Project/Edit/{projectId}");
            var form = (IHtmlFormElement)page.QuerySelector("input[name='DescriptionFileNamesCount']")!.Closest("form")!;

            var fields = FormFields(form).Append(new("ProposalPdfFileName", "forged.pdf")).ToList();
            var response = await client.PostAsync($"/Project/Edit/{projectId}", new FormUrlEncodedContent(fields));

            // without text and without any file the description rule still applies
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = new AngleSharp.Html.Parser.HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync());
            Assert.Contains(result.QuerySelectorAll("[data-valmsg-for='DescriptionFiles']"), e => e.TextContent.Trim() != "");
        }

        /// <summary>Values the browser would send for the form (without file inputs).</summary>
        private static IEnumerable<KeyValuePair<string, string>> FormFields(IHtmlFormElement form)
        {
            foreach (var input in form.QuerySelectorAll("input").OfType<IHtmlInputElement>())
            {
                if (string.IsNullOrEmpty(input.Name) || input.Type is "file" or "submit" or "button")
                    continue;
                if (input.Type is "checkbox" or "radio" && !input.IsChecked)
                    continue;
                yield return new(input.Name, input.Value);
            }
            foreach (var select in form.QuerySelectorAll("select").OfType<IHtmlSelectElement>().Where(s => !string.IsNullOrEmpty(s.Name)))
            {
                foreach (var option in select.Options.Where(o => o.IsSelected))
                    yield return new(select.Name!, option.Value);
            }
            foreach (var area in form.QuerySelectorAll("textarea").OfType<IHtmlTextAreaElement>().Where(t => !string.IsNullOrEmpty(t.Name)))
                yield return new(area.Name!, area.Value);
        }
    }
}
