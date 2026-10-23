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

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using PAP.Web.Models.ExtDataService;
using PAP.Web.Services.GitLab;
using PAP.Web.Services.RedCap;
using PAP.Web.Models.RedCap;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PAP.Web.Test.Services
{
    public class ExternalTransferHttpTests
    {
        private static IOptionsSnapshot<Dictionary<string, ExternalDataServiceOptions>> Options()
        {
            var options = new Mock<IOptionsSnapshot<Dictionary<string, ExternalDataServiceOptions>>>();
            options.SetupGet(o => o.Value).Returns(new Dictionary<string, ExternalDataServiceOptions>
            {
                ["Redcap"] = new() { BaseUrl = "https://example.test/api/", AccessToken = "test" },
                ["GitLab"] = new()
                {
                    BaseUrl = "https://example.test/api/v4/", AccessToken = "test", PathSegment = "projects",
                    NameSpace = new NamespaceOptions { ProjectId = 3575 }
                }
            });
            return options.Object;
        }

        [Theory]
        [InlineData("[]", false)]
        [InlineData("[{\"record_id\":\"hash\"}]", true)]
        public async Task RedCapLookup_DistinguishesExistingAndMissingRecords(string body, bool expected)
        {
            using var handler = new Handler(async request =>
            {
                var form = await request.Content!.ReadAsStringAsync();
                Assert.Contains("records%5B0%5D=hash", form);
                return Json(body);
            });
            using var client = new HttpClient(handler);
            var service = new RedCapService(client, Options(), NullLoggerFactory.Instance);
            Assert.Equal(expected, await service.RecordExistsAsync("hash"));
        }

        [Theory]
        [InlineData(HttpStatusCode.Forbidden, "[]")]
        [InlineData(HttpStatusCode.OK, "{\"error\":\"export denied\"}")]
        [InlineData(HttpStatusCode.OK, "invalid json")]
        [InlineData(HttpStatusCode.OK, "[{\"record_id\":\"other\"}]")]
        public async Task RedCapLookup_FailuresNeverMeanRecordIsAbsent(HttpStatusCode status, string body)
        {
            using var handler = new Handler(_ => Task.FromResult(Json(body, status)));
            using var client = new HttpClient(handler);
            var service = new RedCapService(client, Options(), NullLoggerFactory.Instance);
            await Assert.ThrowsAnyAsync<Exception>(() => service.RecordExistsAsync("hash"));
        }

        [Theory]
        [InlineData("[]", null)]
        [InlineData("[{\"iid\":42}]", 42)]
        public async Task GitLabLookup_UsesExactLabels(string body, int? expected)
        {
            using var handler = new Handler(request =>
            {
                Assert.Contains("labels=Project%20Master%2Chash", request.RequestUri!.Query);
                return Task.FromResult(Json(body));
            });
            using var client = new HttpClient(handler);
            var service = new GitLabService(client, Options(), NullLoggerFactory.Instance);
            Assert.Equal(expected, (await service.FindMasterIssueAsync("hash"))?.Iid);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadGateway, "[]")]
        [InlineData(HttpStatusCode.OK, "[{\"iid\":1},{\"iid\":2}]")]
        public async Task GitLabLookup_RejectsFailuresAndAmbiguousMatches(HttpStatusCode status, string body)
        {
            using var handler = new Handler(_ => Task.FromResult(Json(body, status)));
            using var client = new HttpClient(handler);
            var service = new GitLabService(client, Options(), NullLoggerFactory.Instance);
            await Assert.ThrowsAnyAsync<Exception>(() => service.FindMasterIssueAsync("hash"));
        }

        [Fact]
        public async Task GitLabComments_SearchesBeyondFirstPage()
        {
            const string marker = "<!-- pap-datarequest:hash:12 -->";
            var calls = 0;
            using var handler = new Handler(request =>
            {
                calls++;
                Assert.Contains($"page={calls}", request.RequestUri!.Query);
                return Task.FromResult(Json(calls == 1
                    ? JsonSerializer.Serialize(Enumerable.Repeat(new { body = "unrelated" }, 100))
                    : JsonSerializer.Serialize(new[] { new { body = marker } })));
            });
            using var client = new HttpClient(handler);
            var service = new GitLabService(client, Options(), NullLoggerFactory.Instance);
            Assert.True(await service.HasCommentAsync("42", marker));
            Assert.Equal(2, calls);
        }

        [Fact]
        public async Task GitLabComments_FailedLookupThrows()
        {
            using var handler = new Handler(_ => Task.FromResult(Json("[]", HttpStatusCode.Forbidden)));
            using var client = new HttpClient(handler);
            var service = new GitLabService(client, Options(), NullLoggerFactory.Instance);
            await Assert.ThrowsAsync<HttpRequestException>(() => service.HasCommentAsync("42", "marker"));
        }

        [Theory]
        [InlineData("https://example.test/survey")]
        [InlineData("\"https://example.test/survey\"")]
        public async Task RedCapSurveyLink_AcceptsPlainAndJsonUrls(string body)
        {
            using var handler = new Handler(async request =>
            {
                var form = await request.Content!.ReadAsStringAsync();
                Assert.Contains("content=surveyLink", form);
                Assert.Contains("instrument=neues_projekt", form);
                return Json(body);
            });
            using var client = new HttpClient(handler);
            var service = new RedCapService(client, Options(), NullLoggerFactory.Instance);
            Assert.Equal("https://example.test/survey", await service.GetSurveyLinkAsync("hash", "neues_projekt"));
        }

        [Theory]
        [InlineData(HttpStatusCode.Forbidden, "https://example.test/survey")]
        [InlineData(HttpStatusCode.OK, "javascript:alert(1)")]
        [InlineData(HttpStatusCode.OK, "{\"error\":\"unavailable\"}")]
        public async Task RedCapSurveyLink_RejectsFailedAndInvalidResponses(HttpStatusCode status, string body)
        {
            using var handler = new Handler(_ => Task.FromResult(Json(body, status)));
            using var client = new HttpClient(handler);
            var service = new RedCapService(client, Options(), NullLoggerFactory.Instance);
            await Assert.ThrowsAnyAsync<Exception>(() => service.GetSurveyLinkAsync("hash", "neues_projekt"));
        }

        // writing calls: request contract and response handling, replaces the former tests against real systems

        [Fact]
        public async Task RedCapCreate_ImportsTheRecordAndRequiresItsConfirmation()
        {
            Dictionary<string, string> fields = [];
            using var handler = new Handler(async request =>
            {
                Assert.Equal(HttpMethod.Post, request.Method);
                fields = await MultipartFieldsAsync(request);
                return Json("[\"hash\"]");
            });
            using var client = new HttpClient(handler);
            var service = new RedCapService(client, Options(), NullLoggerFactory.Instance);

            var result = await service.CreateProjectAsync(Record());

            Assert.True(result.Success);
            Assert.Equal("hash", result.ExternalId);
            Assert.Equal("test", fields["token"]);
            Assert.Equal("record", fields["content"]);
            Assert.Equal("import", fields["action"]);
            Assert.Equal("normal", fields["overwriteBehavior"]);
            Assert.Equal("ids", fields["returnContent"]);
            using var data = JsonDocument.Parse(fields["data"]);
            Assert.Equal("hash", data.RootElement.EnumerateArray().Single().GetProperty("record_id").GetString());
        }

        [Fact]
        public async Task RedCapCreate_ReportsRejectedImports()
        {
            using var handler = new Handler(_ => Task.FromResult(Json("{\"error\":\"invalid field\"}", HttpStatusCode.BadRequest)));
            using var client = new HttpClient(handler);
            var service = new RedCapService(client, Options(), NullLoggerFactory.Instance);

            var result = await service.CreateProjectAsync(Record());

            Assert.False(result.Success);
            Assert.Contains("invalid field", result.ErrorMessage);
        }

        [Theory]
        [InlineData("[\"other\"]")]
        [InlineData("[]")]
        [InlineData("[\"hash\",\"other\"]")]
        public async Task RedCapCreate_RejectsUnconfirmedRecordIds(string body)
        {
            using var handler = new Handler(_ => Task.FromResult(Json(body)));
            using var client = new HttpClient(handler);
            var service = new RedCapService(client, Options(), NullLoggerFactory.Instance);

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateProjectAsync(Record()));
        }

        [Theory]
        [InlineData(HttpStatusCode.OK, true)]
        [InlineData(HttpStatusCode.BadRequest, false)]
        public async Task RedCapUpload_SendsTheFileForRecordAndField(HttpStatusCode status, bool expected)
        {
            Dictionary<string, string> fields = [];
            string? fileName = null;
            using var handler = new Handler(async request =>
            {
                fields = await MultipartFieldsAsync(request);
                fileName = ((MultipartFormDataContent)request.Content!)
                    .Single(p => p.Headers.ContentDisposition?.Name?.Trim('"') == "file").Headers.ContentDisposition!.FileName?.Trim('"');
                return Json("", status);
            });
            using var client = new HttpClient(handler);
            var service = new RedCapService(client, Options(), NullLoggerFactory.Instance);

            Assert.Equal(expected, await service.UploadFileAsync("hash", "doc_upload", "content"u8.ToArray(), "description.pdf"));
            Assert.Equal("test", fields["token"]);
            Assert.Equal("file", fields["content"]);
            Assert.Equal("import", fields["action"]);
            Assert.Equal("hash", fields["record"]);
            Assert.Equal("doc_upload", fields["field"]);
            Assert.Equal("content", fields["file"]);
            Assert.Equal("description.pdf", fileName);
        }

        [Theory]
        [InlineData(HttpStatusCode.Created, true)]
        [InlineData(HttpStatusCode.Forbidden, false)]
        public async Task GitLabComment_PostsANoteToTheIssue(HttpStatusCode status, bool expected)
        {
            HttpRequestMessage? sent = null;
            string? body = null;
            using var handler = new Handler(async request =>
            {
                sent = request;
                body = await request.Content!.ReadAsStringAsync();
                return Json("{}", status);
            });
            using var client = new HttpClient(handler);
            var service = new GitLabService(client, Options(), NullLoggerFactory.Instance);

            Assert.Equal(expected, await service.AddCommentAsync("42", "approved"));
            Assert.Equal(HttpMethod.Post, sent!.Method);
            Assert.Equal("https://example.test/api/v4/projects/3575/issues/42/notes", sent.RequestUri!.ToString());
            Assert.Equal(new AuthenticationHeaderValue("Bearer", "test"), client.DefaultRequestHeaders.Authorization);
            Assert.Equal("approved", JsonDocument.Parse(body!).RootElement.GetProperty("body").GetString());
        }

        [Fact]
        public async Task GitLabCreate_IsNotSupported_AndSendsNoRequest()
        {
            // master issues are created outside PAP; PAP only looks them up and comments
            using var handler = new Handler(_ => throw new InvalidOperationException("No request expected."));
            using var client = new HttpClient(handler);
            var service = new GitLabService(client, Options(), NullLoggerFactory.Instance);

            await Assert.ThrowsAsync<NotSupportedException>(() => service.CreateProjectAsync(null!));
        }

        private static ProjectRecord Record() => new()
        {
            record_id = "hash", title = "Test", akronym = "test", short_desc = "Test", contact_pi_email = "pi@example.org",
            org_other = "", contact_email = "contact@example.org", legal_basis_other = "", financing_other = "",
            scope_other = "", type_other = "", data_categories_other = ""
        };

        private static async Task<Dictionary<string, string>> MultipartFieldsAsync(HttpRequestMessage request)
        {
            var fields = new Dictionary<string, string>();
            foreach (var part in (MultipartFormDataContent)request.Content!)
                fields[part.Headers.ContentDisposition!.Name!.Trim('"')] = await part.ReadAsStringAsync();
            return fields;
        }

        private static HttpResponseMessage Json(string body, HttpStatusCode status = HttpStatusCode.OK) =>
            new(status) { Content = new StringContent(body) };

        private sealed class Handler(Func<HttpRequestMessage, Task<HttpResponseMessage>> send) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => send(request);
        }
    }
}
