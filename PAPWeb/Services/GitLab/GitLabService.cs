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
using System.Web;

namespace PAP.Web.Services.GitLab
{
    public class GitLabService : ExternalServiceBase<ProjectTemplate, UpdateIssueModel, GitLabIssue>, IExternalCommentService, IExternalMasterIssueLookup
    {
        public GitLabService(HttpClient httpClient, IOptionsSnapshot<Dictionary<string, ExternalDataServiceOptions>> options, ILoggerFactory loggerFactory)
            : base(httpClient, options.Value["GitLab"], loggerFactory) { }

        public override async Task<ExternalProjectResult<GitLabIssue>> CreateProjectAsync(ProjectTemplate model)
        {
            var filePath = HttpUtility.UrlEncode(_options.TemplateFilePath);

            var templatePath = $"{GetProjectApiUrl(_options.NameSpace?.ProjectId.ToString() ?? "")}/repository/files/{filePath}/raw?ref=main";

            var templateResponse = await _httpClient.GetAsync($"{templatePath}");
            if (templateResponse.IsSuccessStatusCode)
            {
                var templateContent = await templateResponse.Content.ReadAsStringAsync();

                templateContent = templateContent.Replace("record_id", model.RecordId)
                                                 .Replace("title", model.Title)
                                                 .Replace("akronym", model.Akronym)
                                                 .Replace("short_desc", model.ShortDesc)
                                                 .Replace("begin_date", model.BeginDate)
                                                 .Replace("end_date", model.EndDate)
                                                 .Replace("hdp_involvement", model.HdpInvolvement)
                                                 .Replace("pseudo_type", model.PseudoType)
                                                 .Replace("hpc_needed", model.HpcNeeded)
                                                 .Replace("contact_pi", model.Contact1?.Name ?? "")
                                                 .Replace("contact_pi_ad", model.Contact1?.AD ?? "")
                                                 .Replace("contact_pi_email", model.Contact1?.Email ?? "")
                                                 .Replace("contact", model.Contact2?.Name ?? "")
                                                 .Replace("contact_ad", model.Contact2?.AD ?? "")
                                                 .Replace("contact_email", model.Contact2?.Email ?? "")
                                                 .Replace("legal_basis", model.LegalBasis ?? "")
                                                 .Replace("ethics_clearance", model.EthicsClearance ?? "")
                                                 .Replace("privacy_clearance", model.PrivacyClearance ?? "")
                                                 .Replace("tbc", model.PrivacyClearanceCtoCode ?? "")
                                                 .Replace("tbc", model.Tbc ?? "")
                                                 .Replace("rcUrl", model.RcUrl ?? "")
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

                var requestUri = $"{GetProjectUrl(_options.NameSpace?.ProjectId.ToString() ?? "")}/issues"; // API!!
                using HttpResponseMessage response = await _httpClient.PostAsync(requestUri, issueJsonContent);
                // READ ID from response

                return await Task.FromResult(new ExternalProjectResult<GitLabIssue>() { Success = response.IsSuccessStatusCode });
            }

            _logger.LogWarning("Gitlab request failed");

            // in future return project
            return await Task.FromResult(new ExternalProjectResult<GitLabIssue>() { Success = false });
        }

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
