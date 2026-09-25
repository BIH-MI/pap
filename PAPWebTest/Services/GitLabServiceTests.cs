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

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Moq.Protected;
using PAP.Web.Models.ExtDataService;
using PAP.Web.Models.GitLab;
using PAP.Web.Services.ExternalDataService;
using PAP.Web.Services.GitLab;
using System.Net;

namespace PAP.Web.Test.Services
{
    public class GitLabServiceTests
    {
        private readonly ServiceProvider _provider;

        public GitLabServiceTests()
        {
            // 1. Test-Daten für ExternalServices bereitstellen
            var inMemorySettings = new Dictionary<string, string?>
            {
                ["ExternalServices:GitLab:BaseUrl"] = "https://gitlab.example.com/api/v4/",
                ["ExternalServices:GitLab:AccessToken"] = "fake-token",
                ["ExternalServices:GitLab:PathSegment"] = "projects",
                ["ExternalServices:GitLab:TemplateFilePath"] = ".gitlab/.issue_templates/master.md",
                ["ExternalServices:GitLab:NameSpace:ProjectId"] = "3575",
                ["ExternalServices:GitLab:NameSpace:Name"] = "biobank",

                ["ExternalServices:Redcap:BaseUrl"] = "https://redcap.example.com/api",
                ["ExternalServices:Redcap:AccessToken"] = "redcap-token"
            };

            IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

            var services = new ServiceCollection();

            // Options registrieren
            services.Configure<Dictionary<string, ExternalDataServiceOptions>>(
                configuration.GetSection("ExternalServices"));

            // Mock HttpMessageHandler, damit kein echter HTTP-Call rausgeht
            const string issueJson = "{ \"iid\": 123, \"title\": \"Test Issue\", \"description\": \"7ee8edda95d346e6d147d41cbdf075090d03fe5bf0b9e0c8e2a0465ebd5226d1\" }";
            var handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);
            handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(request => request.Method == HttpMethod.Get
                        && request.RequestUri!.AbsoluteUri == "https://gitlab.example.com/api/v4/projects/3575/issues/123"),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(() => new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(issueJson)
                });

            handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(request => request.Method == HttpMethod.Get
                        && request.RequestUri!.AbsolutePath == "/api/v4/projects/3575/issues"
                        && request.RequestUri.Query.Contains("labels=Project%20Master%2C7ee8edda95d346e6d147d41cbdf075090d03fe5bf0b9e0c8e2a0465ebd5226d1")),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(() => new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent($"[{issueJson}]")
                });

            var httpClient = new HttpClient(handlerMock.Object)
            {
                BaseAddress = new Uri("https://gitlab.example.com/api/v4/")
            };

            services.AddSingleton<HttpClient>(httpClient);

            // Logging
            services.AddLogging();

            // Deinen Service registrieren
            services.AddScoped<IExternalService<ProjectTemplate, UpdateIssueModel, GitLabIssue>, GitLabService>();

            _provider = services.BuildServiceProvider();
        }



        [Fact]
        public async Task GetIssueAsync_ShouldReturnIssue_WhenApiReturnsOk()
        {
            // Arrange
            var service = _provider.GetRequiredService<IExternalService<ProjectTemplate, UpdateIssueModel, GitLabIssue>>();

            string pUrl = service.GetProjectUrl("123");
            string pApiUrl = service.GetProjectApiUrl("123");

            // Act
            var issue = await service.GetProjectAsync("123");

            // Assert
            Assert.NotNull(pUrl);
            Assert.NotNull(pApiUrl);

            Assert.NotNull(issue);
            Assert.Equal(123, issue.Iid);
            Assert.Equal("Test Issue", issue?.Title);
        }


        [Fact]
        public async Task FindIssueAsync_ShouldReturnIssue_WhenApiReturnsOk()
        {
            // Arrange
            var service = _provider.GetRequiredService<IExternalService<ProjectTemplate, UpdateIssueModel, GitLabIssue>>();

            // Act
            var issue = await service.FindProjectAsync("7ee8edda95d346e6d147d41cbdf075090d03fe5bf0b9e0c8e2a0465ebd5226d1");

            // Assert
            Assert.NotNull(issue);
            Assert.Equal("Test Issue", issue?.Title);
            Assert.Equal("7ee8edda95d346e6d147d41cbdf075090d03fe5bf0b9e0c8e2a0465ebd5226d1", issue?.Description);
        }
    }
}
