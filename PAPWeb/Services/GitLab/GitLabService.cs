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

using Microsoft.Extensions.Options;
using PAP.Web.Models.ExtDataService;
using PAP.Web.Models.GitLab;
using PAP.Web.Services.ExternalDataService;
using System.Text;
using System.Text.Json;

namespace PAP.Web.Services.GitLab
{
    public class GitLabService : ExternalServiceBase<ProjectTemplate, UpdateIssueModel, GitLabIssue>, IExternalCommentService, IExternalMasterIssueLookup
    {
        public GitLabService(HttpClient httpClient, IOptionsSnapshot<Dictionary<string, ExternalDataServiceOptions>> options, ILoggerFactory loggerFactory)
            : base(httpClient, options.Value["GitLab"], loggerFactory) { }

        /// <summary>
        /// Master issues are created outside PAP; PAP only looks them up and comments on approval
        /// (<see cref="FindMasterIssueAsync"/>, <see cref="AddCommentAsync"/>).
        /// </summary>
        public override Task<ExternalProjectResult<GitLabIssue>> CreateProjectAsync(ProjectTemplate model) =>
            throw new NotSupportedException("PAP does not create GitLab master issues.");

        public override async Task<GitLabIssue?> GetProjectAsync(string externalId)
        {
            var url = $"{GetProjectApiUrl(_options.NameSpace?.ProjectId.ToString() ?? "")}/issues/{externalId}";

            using var response = await _httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<GitLabIssue>(body);
            }

            return await Task.FromResult<GitLabIssue?>(null);
        }

        public override async Task<ExternalProjectResult<GitLabIssue>> UpdateProjectAsync(string externalId, UpdateIssueModel model)
        {
            return await Task.FromResult(new ExternalProjectResult<GitLabIssue>() { Success = false });
        }

        public override async Task<GitLabIssue?> FindProjectAsync(string search)
        {
            try
            {
                return await FindMasterIssueAsync(search);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "GitLab master issue lookup failed for record {RecordId}", search);
                return null;
            }
        }

        public async Task<GitLabIssue?> FindMasterIssueAsync(string search)
        {
            var labels = Uri.EscapeDataString($"Project Master,{search}");
            var url = $"{GetProjectApiUrl(_options.NameSpace?.ProjectId.ToString() ?? "")}/issues?labels={labels}&per_page=2";
            using var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var issues = JsonSerializer.Deserialize<GitLabIssue[]>(await response.Content.ReadAsStringAsync())
                ?? throw new InvalidOperationException("Unexpected GitLab issue lookup response.");
            return issues.Length switch
            {
                0 => null,
                1 => issues[0],
                _ => throw new InvalidOperationException("Multiple GitLab master issues match the project.")
            };
        }

        public async Task<bool> HasCommentAsync(string externalId, string marker)
        {
            for (var page = 1; ; page++)
            {
                var url = $"{GetProjectApiUrl(_options.NameSpace?.ProjectId.ToString() ?? "")}/issues/{externalId}/notes?per_page=100&page={page}";
                using var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                var notes = document.RootElement;
                foreach (var note in notes.EnumerateArray())
                {
                    if (note.GetProperty("body").GetString()?.Contains(marker, StringComparison.Ordinal) == true)
                        return true;
                }
                if (notes.GetArrayLength() < 100)
                    return false;
            }
        }

        public override string GetProjectUrl(string externalId)
        {
            var uri = new Uri($"{_httpClient.BaseAddress!}");

            return $"{uri.Scheme}://{uri.Host}/projects/{_options.NameSpace?.ProjectId}";
        }

        //public async Task<bool> AddIssueCommentAsync(int issueIid, ProjectTemplate model)
        //{

        //}
        public async Task<bool> AddCommentAsync(string externalId, string comment)
        {
            var url = $"{GetProjectApiUrl(_options.NameSpace?.ProjectId.ToString() ?? "")}/issues/{externalId}/notes";

            var json = JsonSerializer.Serialize(new { body = comment });
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var response = await _httpClient.PostAsync(url, content);

            return response.IsSuccessStatusCode;
        }
    }
}
