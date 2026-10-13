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
using PAP.Web.Extensions;
using PAP.Web.Models.GitLab;
using PAP.Web.Models.RedCap;
using PAP.Web.Services.ExternalDataService;
using PAP.Web.Services.GitLab;
using PAP.Web.Services.RedCap;

namespace PAP.Web.Test.Services
{
    public class ExternalIntegrationAvailabilityTests
    {
        [Theory]
        [InlineData("", "", false, false)]
        [InlineData("redcap-token", "", true, false)]
        [InlineData("", "gitlab-token", false, false)]
        [InlineData("redcap-token", "gitlab-token", true, true)]
        public void Registration_UsesTheSameTokenRulesForServicesAndAvailability(
            string redCapToken, string gitLabToken, bool redCapEnabled, bool gitLabEnabled)
        {
            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ExternalServices:Redcap:BaseUrl"] = "https://redcap.example.test/api/",
                ["ExternalServices:Redcap:AccessToken"] = redCapToken,
                ["ExternalServices:GitLab:BaseUrl"] = "https://gitlab.example.test/api/v4/",
                ["ExternalServices:GitLab:AccessToken"] = gitLabToken
            }).Build();
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddExternalDataServices(config);

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();
            var availability = scope.ServiceProvider.GetRequiredService<ExternalIntegrationAvailability>();
            Assert.Equal(redCapEnabled, availability.RedCapEnabled);
            Assert.Equal(gitLabEnabled, availability.GitLabEnabled);

            var redCap = scope.ServiceProvider.GetRequiredService<IExternalService<ProjectRecord, ProjectRecord, ProjectRecord>>();
            var gitLab = scope.ServiceProvider.GetRequiredService<IExternalService<ProjectTemplate, UpdateIssueModel, GitLabIssue>>();
            Assert.Equal(redCapEnabled, redCap is RedCapService);
            Assert.Equal(!redCapEnabled, redCap is DefaultRedCapService);
            Assert.Equal(gitLabEnabled, gitLab is GitLabService);
            Assert.Equal(!gitLabEnabled, gitLab is DefaultGitLabService);
        }

        [Fact]
        public void MissingServiceConfiguration_DisablesBothIntegrations()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddExternalDataServices(new ConfigurationBuilder().Build());

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();
            var availability = scope.ServiceProvider.GetRequiredService<ExternalIntegrationAvailability>();
            Assert.False(availability.RedCapEnabled);
            Assert.False(availability.GitLabEnabled);
            Assert.IsType<DefaultRedCapService>(scope.ServiceProvider.GetRequiredService<IExternalService<ProjectRecord, ProjectRecord, ProjectRecord>>());
            Assert.IsType<DefaultGitLabService>(scope.ServiceProvider.GetRequiredService<IExternalService<ProjectTemplate, UpdateIssueModel, GitLabIssue>>());
        }
    }
}
