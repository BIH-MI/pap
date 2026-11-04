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

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using PAP.Web.Models.ExtDataService;
using PAP.Web.Models.GitLab;
using PAP.Web.Services.ExternalDataService;
using PAP.Web.Services.GitLab;
using System.Net;
using System.Text.Json;

namespace PAP.Web.Test.Services
{
    /// <summary>Lookup of the master issue by the record ID in its project information table.</summary>
    public class GitLabMasterIssueTests
    {
        private const string RecordId = "f73460dae506";

        private const string Table = """
            | Projektinformationen |  |
            |----------------------|--|
            | Record ID | `f73460dae506` |
            | Projekttitel | `Bildgestütztes Monitoring` |
            | Akronym | `cftrm` |
            """;

        private readonly MemoryCache cache = new(new MemoryCacheOptions());
        private readonly List<HttpRequestMessage> requests = [];

        [Theory]
        [InlineData("| Record ID | `f73460dae506` |")]
        [InlineData("Record ID | `f73460dae506`")]
        [InlineData("| **Record ID** | f73460dae506 |")]
        [InlineData("|record id|`F73460DAE506`|")]
        [InlineData(Table)]
        public void ReadRecordId_AcceptsTheTableRowFormats(string description) =>
            Assert.Equal(RecordId, GitLabService.ReadRecordId(description));

        [Theory]
        [InlineData(null)]
        [InlineData("Siehe f73460dae506 im Text")]
        [InlineData("| Record ID | `f73460dae5067` | x")]
        [InlineData("| Record ID | `[tbc]` |")]
        [InlineData("| Record ID | `f73460dae506` |\n| Record ID | `0123456789ab` |")]
        public void ReadRecordId_RejectsMissingOrContradictingRows(string? description)
        {
            var value = GitLabService.ReadRecordId(description);
            Assert.True(value is null || value != RecordId);
        }

        [Fact]
        public async Task Lookup_SearchesDescriptionsOfAllIssuesAndChecksTheRecordIdExactly()
        {
            var service = Service(_ => Json(Issues(
                Issue(41, "| Record ID | `f73460dae5067` |"),
                Issue(42, Table, labels: ["Project Master"]),
                Issue(43, $"Kommentar zu {RecordId}"))));

            var issue = await service.FindMasterIssueAsync(RecordId);

            Assert.Equal(42, issue?.Iid);
            var query = Assert.Single(requests).RequestUri!.Query;
            Assert.Contains($"search={RecordId}", query);
            Assert.Contains("in=description", query);
            Assert.Contains("state=all", query);
            Assert.DoesNotContain("labels=", query);
        }

        [Fact]
        public async Task Lookup_FindsIssueWithoutMasterLabel()
        {
            var service = Service(_ => Json(Issues(Issue(42, "Record ID | `f73460dae506`", title: "Irgendein Titel"))));
            Assert.Equal(42, (await service.FindMasterIssueAsync(RecordId))?.Iid);
        }

        [Theory]
        [InlineData("[]")]
        [InlineData("[{\"iid\":42,\"description\":\"| Record ID | `0123456789ab` |\"}]")]
        public async Task Lookup_ReturnsNullWithoutMatchingRow(string body)
        {
            var service = Service(_ => Json(body));
            Assert.Null(await service.FindMasterIssueAsync(RecordId));
        }

        [Fact]
        public async Task Lookup_PrefersLabelThenTitleAmongSeveralMatches()
        {
            var service = Service(_ => Json(Issues(
                Issue(41, Table, title: "Kopie"),
                Issue(42, Table, title: "Project Master Issue: cftrm"),
                Issue(43, Table, title: "Project Master Issue: cftrm", labels: ["project master"]))));
            Assert.Equal(43, (await service.FindMasterIssueAsync(RecordId))?.Iid);
        }

        [Fact]
        public async Task Lookup_UsesConfiguredLabelAndTitlePrefix()
        {
            var service = Service(_ => Json(Issues(
                Issue(41, Table, title: "Project Master Issue: cftrm", labels: ["Project Master"]),
                Issue(42, Table, title: "Stammissue cftrm", labels: ["Stamm"]))),
                label: "Stamm", titlePrefix: "Stammissue");
            Assert.Equal(42, (await service.FindMasterIssueAsync(RecordId))?.Iid);
        }

        [Fact]
        public async Task Lookup_RejectsEquallyRankedMatches()
        {
            var service = Service(_ => Json(Issues(
                Issue(41, Table, title: "Project Master Issue: a", labels: ["Project Master"]),
                Issue(42, Table, title: "Project Master Issue: b", labels: ["Project Master"]))));
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.FindMasterIssueAsync(RecordId));
        }

        [Theory]
        [InlineData(HttpStatusCode.BadGateway, "[]")]
        [InlineData(HttpStatusCode.OK, "{\"message\":\"error\"}")]
        public async Task Lookup_FailuresNeverMeanIssueIsAbsent(HttpStatusCode status, string body)
        {
            var service = Service(_ => Json(body, status));
            await Assert.ThrowsAnyAsync<Exception>(() => service.FindMasterIssueAsync(RecordId));
        }

        [Theory]
        [InlineData("")]
        [InlineData("abc&labels=x")]
        public async Task Lookup_RejectsInvalidRecordIds(string recordId)
        {
            var service = Service(_ => Json("[]"));
            await Assert.ThrowsAsync<ArgumentException>(() => service.FindMasterIssueAsync(recordId));
            Assert.Empty(requests);
        }

        [Fact]
        public async Task Lookup_CachesTheIssueNumberButRechecksTheIssue()
        {
            var service = Service(request => request.RequestUri!.AbsolutePath.EndsWith("/issues/42")
                ? Json(JsonSerializer.Serialize(Issue(42, Table)))
                : Json(Issues(Issue(42, Table))));

            await service.FindMasterIssueAsync(RecordId);
            var second = await service.FindMasterIssueAsync(RecordId);

            Assert.Equal(42, second?.Iid);
            Assert.Equal(2, requests.Count);
            Assert.EndsWith("/projects/3575/issues/42", requests[1].RequestUri!.AbsolutePath);
        }

        [Fact]
        public async Task Lookup_SearchesAgainWhenTheCachedIssueNoLongerHoldsTheRecord()
        {
            var service = Service(request => request.RequestUri!.AbsolutePath.EndsWith("/issues/42")
                ? Json(JsonSerializer.Serialize(Issue(42, "| Record ID | `0123456789ab` |")))
                : Json(requests.Count == 1 ? Issues(Issue(42, Table)) : Issues(Issue(50, Table))));

            await service.FindMasterIssueAsync(RecordId);
            var second = await service.FindMasterIssueAsync(RecordId);

            Assert.Equal(50, second?.Iid);
            Assert.Equal(3, requests.Count);
        }

        [Theory]
        [InlineData("https://evil.test/group/project/-/issues/42")]
        [InlineData("javascript:alert(1)")]
        public async Task Lookup_DropsLinksOutsideTheGitLabHost(string webUrl)
        {
            var service = Service(_ => Json(Issues(Issue(42, Table, webUrl: webUrl))));
            var issue = await service.FindMasterIssueAsync(RecordId);
            Assert.NotNull(issue);
            Assert.Null(issue.WebUrl);
        }

        [Fact]
        public async Task Lookup_KeepsLinksOnTheGitLabHost()
        {
            var service = Service(_ => Json(Issues(Issue(42, Table))));
            Assert.Equal("https://example.test/group/project/-/issues/42", (await service.FindMasterIssueAsync(RecordId))?.WebUrl);
        }

        [Fact]
        public async Task Comments_CountOnlyTheMarkerAsLineOfItsOwn()
        {
            var marker = ProjectExternalTransferService.CreateCommentMarker(RecordId, 12);
            var notes = new[] { new { body = $"| Datenkategorien | `{marker}` |" }, new { body = $"Text\n{marker}" } };
            var service = Service(_ => Json(JsonSerializer.Serialize(notes)));

            Assert.True(await service.HasCommentAsync("42", marker));
            Assert.False(GitLabService.HasMarkerLine(notes[0].body, marker));
        }

        [Fact]
        public async Task Comments_CacheOnlyAFoundMarker()
        {
            var marker = ProjectExternalTransferService.CreateCommentMarker(RecordId, 12);
            var found = false;
            var service = Service(_ => Json(found ? JsonSerializer.Serialize(new[] { new { body = marker } }) : "[]"));

            Assert.False(await service.HasCommentAsync("42", marker));
            found = true;
            Assert.True(await service.HasCommentAsync("42", marker));
            Assert.True(await service.HasCommentAsync("42", marker));
            Assert.Equal(2, requests.Count);
        }

        [Fact]
        public async Task Comments_RejectionIsReported()
        {
            var service = Service(_ => Json("{\"message\":\"403 Forbidden\"}", HttpStatusCode.Forbidden));
            Assert.False(await service.AddCommentAsync("42", "text"));
        }

        [Fact]
        public void Comment_KeepsRequestTextsFromControllingTheIssue()
        {
            var marker = ProjectExternalTransferService.CreateCommentMarker(RecordId, 12);
            var template = new ProjectTemplate
            {
                DataCategories = "Labor\n/close\n@all",
                HpcNeeded = "Nein",
                PrivacyClearance = "a | b",
                PseudoType = "`code`",
                Tbc = $"<b>x</b>\r\n{ProjectExternalTransferService.CreateCommentMarker(RecordId, 13)}"
            };

            var comment = ProjectExternalTransferService.CreateComment(12, template, marker);
            var lines = comment.Split('\n');

            Assert.DoesNotContain(lines[..^1], line => line.StartsWith('/') || line.StartsWith('@') || line.StartsWith('<'));
            Assert.Equal(marker, lines[^1]);
            Assert.Contains("| Datenkategorien | `Labor`<br>`/close`<br>`@all` |", comment);
            Assert.Contains("`a \\| b`", comment);
            Assert.Contains("`'code'`", comment);
            Assert.False(GitLabService.HasMarkerLine(comment, ProjectExternalTransferService.CreateCommentMarker(RecordId, 13)));
            Assert.True(GitLabService.HasMarkerLine(comment, marker));
        }

        [Fact]
        public void Comment_ShowsADashForEmptyValues() =>
            Assert.Equal("–", ProjectExternalTransferService.Cell(" \n "));

        private GitLabService Service(Func<HttpRequestMessage, HttpResponseMessage> send, string? label = null, string? titlePrefix = null)
        {
            var options = new Mock<IOptionsSnapshot<Dictionary<string, ExternalDataServiceOptions>>>();
            options.SetupGet(o => o.Value).Returns(new Dictionary<string, ExternalDataServiceOptions>
            {
                ["GitLab"] = new()
                {
                    BaseUrl = "https://example.test/api/v4/", AccessToken = "test", PathSegment = "projects",
                    NameSpace = new NamespaceOptions { ProjectId = 3575 },
                    MasterIssueLabel = label, MasterIssueTitlePrefix = titlePrefix
                }
            });
            var client = new HttpClient(new Handler(request =>
            {
                requests.Add(request);
                return send(request);
            }));
            return new GitLabService(client, options.Object, NullLoggerFactory.Instance, cache);
        }

        private static GitLabIssue Issue(int iid, string description, string title = "Project Master Issue: cftrm",
            string[]? labels = null, string? webUrl = null) => new()
            {
                Iid = iid, Title = title, Description = description, Labels = labels ?? [],
                WebUrl = webUrl ?? $"https://example.test/group/project/-/issues/{iid}"
            };

        private static string Issues(params GitLabIssue[] issues) => JsonSerializer.Serialize(issues);

        private static HttpResponseMessage Json(string body, HttpStatusCode status = HttpStatusCode.OK) =>
            new(status) { Content = new StringContent(body) };

        private sealed class Handler(Func<HttpRequestMessage, HttpResponseMessage> send) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
                Task.FromResult(send(request));
        }
    }
}
