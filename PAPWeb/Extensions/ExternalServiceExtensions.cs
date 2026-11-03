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

using Microsoft.Extensions.DependencyInjection.Extensions;
using PAP.Web.Extensions;
using PAP.Web.Models.ExtDataService;
using PAP.Web.Models.GitLab;
using PAP.Web.Models.RedCap;
using PAP.Web.Services.ExternalDataService;
using PAP.Web.Services.GitLab;
using PAP.Web.Services.RedCap;

namespace PAP.Web.Extensions
{
    public static class ExternalServiceExtensions
    {
        public static IServiceCollection AddExternalDataServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ProjectExternalTransferService>();
            services.AddScoped<ProjectExternalCardService>();

            services.Configure<Dictionary<string, ExternalDataServiceOptions>>(
                configuration.GetSection("ExternalServices"));

            var externalOptions = configuration.GetSection("ExternalServices")
                .Get<Dictionary<string, ExternalDataServiceOptions>>() ?? new();

            var gitLabConfigured = externalOptions.TryGetValue("GitLab", out var gitLabOptions)
                && !string.IsNullOrWhiteSpace(gitLabOptions.AccessToken);
            var redCapConfigured = externalOptions.TryGetValue("Redcap", out var redcapOptions)
                && !string.IsNullOrWhiteSpace(redcapOptions.AccessToken);
            services.AddSingleton(new ExternalIntegrationAvailability(redCapConfigured, gitLabConfigured));

            if (gitLabConfigured && redCapConfigured)
            {
                // Master issue numbers and written notes are cached (GitLabService).
                services.AddMemoryCache();
                services.AddHttpClient<IExternalService<ProjectTemplate, UpdateIssueModel, GitLabIssue>, GitLabService>();
            }
            else
            {
                services.AddHttpClient<IExternalService<ProjectTemplate, UpdateIssueModel, GitLabIssue>, DefaultGitLabService>();
            }

            if (redCapConfigured)
            {
                services.AddHttpClient<IExternalService<ProjectRecord, ProjectRecord, ProjectRecord>, RedCapService>();
            }
            else
            {
                services.AddHttpClient<IExternalService<ProjectRecord, ProjectRecord, ProjectRecord>, DefaultRedCapService>();
            }

            return services;
        }
    }
}
