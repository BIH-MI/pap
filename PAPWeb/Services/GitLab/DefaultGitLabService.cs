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

using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.Extensions.Options;
using PAP.Web.Models.ExtDataService;
using PAP.Web.Models.GitLab;
using PAP.Web.Services.ExternalDataService;

namespace PAP.Web.Services.GitLab
{
    public class DefaultGitLabService : ExternalServiceBase<ProjectTemplate, UpdateIssueModel, GitLabIssue>, IExternalCommentService
    {
        public DefaultGitLabService(HttpClient httpClient, IOptionsSnapshot<Dictionary<string, ExternalDataServiceOptions>> options, ILoggerFactory loggerFactory)
            : base(httpClient, options.Value.GetValueOrDefault("GitLab") ?? new ExternalDataServiceOptions { BaseUrl = "http://localhost/" }, loggerFactory) { }

        public override async Task<ExternalProjectResult<GitLabIssue>> CreateProjectAsync(ProjectTemplate model)
        {
            return await Task.FromResult(new ExternalProjectResult<GitLabIssue>() { Success = false, ErrorMessage = "No service available" });
        }

        public override Task<GitLabIssue?> GetProjectAsync(string externalId)
        {
            return Task.FromResult<GitLabIssue?>(null);
        }

        public override async Task<ExternalProjectResult<GitLabIssue>> UpdateProjectAsync(string externalId, UpdateIssueModel model)
        {
            return await Task.FromResult(new ExternalProjectResult<GitLabIssue>() { Success = false, ErrorMessage = "No service available" });
        }

        public override string GetProjectUrl(string externalId)
        {
            return string.Empty;
        }

        public override async Task<GitLabIssue?> FindProjectAsync(string search)
        {
            return await Task.FromResult<GitLabIssue?>(null);
        }

        public async Task<bool> AddCommentAsync(string externalId, string comment)
        {
            return await Task.FromResult(false);
        }
    }
}
