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

using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Options;
using NuGet.Packaging.Signing;
using PAP.Web.Models.GitLab;
using System.Text;
using System.Text.Json;
using System.Web;

namespace PAP.Web.Services.GitLab
{
    public class GitLabServiceALT
    {
        private readonly HttpClient _httpClient;
        private readonly GitLabOptions _options;
        private readonly ILogger _logger;
        private readonly JsonSerializerOptions _serializerOptions = new() { PropertyNameCaseInsensitive = true };

        public GitLabServiceALT(HttpClient httpClient, IOptions<GitLabOptions> options, ILogger<GitLabServiceALT> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;

            var baseUri = new Uri(_options.BaseUrl.TrimEnd('/'));

            _httpClient.BaseAddress = baseUri;
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _options.AccessToken);
        }

        public async Task<bool> CreateIssueAsync(ProjectTemplate model)
        {
            var filePath = HttpUtility.UrlEncode(_options.TemplateFilePath);

            var templatePath = $"{_httpClient.BaseAddress!}/projects/{_options.NameSpace.ProjectId}/repository/files/{filePath}/raw?ref=main";

            var templateResponse = await _httpClient.GetAsync($"{templatePath}");
            if (templateResponse.IsSuccessStatusCode)
            {
                var templateContent = await templateResponse.Content.ReadAsStringAsync();

                templateContent = templateContent.Replace("[record_id]", model.RecordId)
                                                 .Replace("[title]", model.Title)
                                                 .Replace("[akronym]", model.Akronym)
                                                 .Replace("[short_desc]", model.ShortDesc)
                                                 .Replace("[begin_date]", model.BeginDate)
                                                 .Replace("[end_date]", model.EndDate)
                                                 .Replace("[hdp_involvement]", model.HdpInvolvement)
                                                 .Replace("[pseudo_type]", model.PseudoType)
                                                 .Replace("[hpc_needed]", model.HpcNeeded)
                                                 .Replace("[contact_pi]", model.Contact1?.Name ?? "")
                                                 .Replace("[contact_pi_ad]", model.Contact1?.AD ?? "")
                                                 .Replace("[contact_pi_email]", model.Contact1?.Email ?? "")
                                                 .Replace("[contact]", model.Contact2?.Name ?? "")
                                                 .Replace("[contact_ad]", model.Contact2?.AD ?? "")
                                                 .Replace("[contact_email]", model.Contact2?.Email ?? "")
                                                 .Replace("[legal_basis]", model.LegalBasis ?? "")
                                                 .Replace("[ethics_clearance]", model.EthicsClearance ?? "")
                                                 .Replace("[privacy_clearance]", model.PrivacyClearance ?? "")
                                                 .Replace("[privacy_clearance_cto_code]", model.PrivacyClearanceCtoCode ?? "")
                                                 .Replace("[tbc]", model.Tbc ?? "")
                                                 .Replace("[rcUrl]", model.RcUrl ?? "")
                                                 ;

                using StringContent issueJsonContent = new(
                   JsonSerializer.Serialize<CreateIssueModel>(new()
                   {
                       title = model?.Title ?? "no title",
                       description = templateContent,
                       labels = $"Project Master,{model?.RecordId}",
                   }),
                   Encoding.UTF8,
                   "application/json");

                var requestUri = $"{_httpClient.BaseAddress!}/projects/{_options.NameSpace.ProjectId}/issues";
                using HttpResponseMessage response = await _httpClient.PostAsync(requestUri, issueJsonContent);
                // READ ID from response

                return response.IsSuccessStatusCode;
            }

            _logger.LogWarning("Gitlab request failed");
            return false;
        }

        public Task<GitLabIssue?> GetIssueAsync(int issueId)
        {
            return Task.FromResult<GitLabIssue?>(null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="identifier"></param>
        /// <returns></returns>
        public async Task<GitLabIssue?> GetIssueAsync(string identifier)
        {
            var url = $"{_httpClient.BaseAddress!}/projects/{_options.NameSpace.ProjectId}/issues?labels={Uri.EscapeDataString(identifier)}";

            var response = await _httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                var issues = JsonSerializer.Deserialize<GitLabIssue[]>(body);

                if (issues != null && issues.Length > 0)
                {
                    return issues[0] ?? null;
                }
            }

            return null; // Kein Issue gefunden
        }

        public Task<bool> UpdateIssueAsync(string issueId, ProjectTemplate model)
        {
            return Task.FromResult(true);
        }

        public Task<string> GetProjectUrlAsync()
        {
            var uri = new Uri($"{_httpClient.BaseAddress!}");

            return Task.FromResult($"{uri.Scheme}://{uri.Host}/projects/{_options.NameSpace.ProjectId}");
        }

        public async Task<bool> IsProjectAvailable()
        {
            var projectUri = new Uri($"{_httpClient.BaseAddress!}/projects/{_options.NameSpace.ProjectId}");
            using HttpResponseMessage response = await _httpClient.GetAsync(projectUri);

            string responseText = await response.Content.ReadAsStringAsync();
            var project = JsonSerializer.Deserialize<GitLabProject>(responseText, _serializerOptions);

            return response.IsSuccessStatusCode && project != null;
        }

        public Task<bool> IsServiceActiveAsync()
        {
            return Task.FromResult(!string.IsNullOrEmpty(_options.AccessToken));
        }

        public async Task<string> GetIssueUrlAsync(string identifier)
        {
            var issue = await GetIssueAsync(identifier);

            return issue?.WebUrl ?? string.Empty;
        }

        public async Task<bool> AddIssueCommentAsync(int issueIid, string comment)
        {
            var url = $"{_httpClient.BaseAddress!}/projects/{_options.NameSpace.ProjectId}/issues/{issueIid}/notes";

            var json = JsonSerializer.Serialize(new { body = comment });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);

            return response.IsSuccessStatusCode;
        }
    }
}