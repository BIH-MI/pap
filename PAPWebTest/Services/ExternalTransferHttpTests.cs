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
using System.Net;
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
                ["GitLab"] = new() { BaseUrl = "https://example.test/api/v4/", AccessToken = "test", PathSegment = "projects" }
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

        private static HttpResponseMessage Json(string body, HttpStatusCode status = HttpStatusCode.OK) =>
            new(status) { Content = new StringContent(body) };

        private sealed class Handler(Func<HttpRequestMessage, Task<HttpResponseMessage>> send) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => send(request);
        }
    }
}
