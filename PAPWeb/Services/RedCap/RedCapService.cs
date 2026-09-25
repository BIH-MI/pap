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
using PAP.Web.Helper;
using PAP.Web.Models.ExtDataService;
using PAP.Web.Models.RedCap;
using PAP.Web.Services.ExternalDataService;
using System.Text;
using System.Text.Json;

namespace PAP.Web.Services.RedCap
{
    public class RedCapService : ExternalServiceBase<ProjectRecord, ProjectRecord, ProjectRecord>, IExternalFileUploadService, IExternalRecordLookup, IExternalSurveyLinks
    {
        private readonly JsonSerializerOptions _jsonSerializerOptions;

        public RedCapService(HttpClient httpClient, IOptionsSnapshot<Dictionary<string, ExternalDataServiceOptions>> options, ILoggerFactory loggerFactory)
            : base(httpClient, options.Value["Redcap"], loggerFactory)
        {
            _jsonSerializerOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public override async Task<ExternalProjectResult<ProjectRecord>> CreateProjectAsync(ProjectRecord model)
        {
            var recordsJson = JsonSerializer.Serialize(Enumerable.Repeat(model, 1));

            using var content = new MultipartFormDataContent
            {
                { new StringContent(_options.AccessToken!), "token" },
                { new StringContent("record"), "content" },

                { new StringContent("import"), "action" },
                { new StringContent("flat"), "type" },
                { new StringContent("normal"), "overwriteBehavior" },

                { new StringContent("json"), "returnFormat" },
                { new StringContent("ids"), "returnContent" },

                { new StringContent("json"), "format" },
                { new StringContent(recordsJson, Encoding.UTF8, "application/json"), "data" }
            };

            using var response = await _httpClient.PostAsync("", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return await Task.FromResult(new ExternalProjectResult<ProjectRecord>() { ErrorMessage = errorContent, Success = false, Data = null, ExternalId = model.record_id });
            }

            var json = await response.Content.ReadAsStringAsync();
            var elements = JsonSerializer.Deserialize<string[]>(json);
            if (elements is not { Length: 1 } || elements[0] != model.record_id)
                throw new InvalidOperationException("REDCap did not confirm the expected record ID.");

            return new ExternalProjectResult<ProjectRecord>() { Success = true, ExternalId = elements[0] };
        }

        public async Task<bool> RecordExistsAsync(string externalId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(externalId);
            using var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["token"] = _options.AccessToken!,
                ["content"] = "record",
                ["action"] = "export",
                ["format"] = "json",
                ["type"] = "flat",
                ["returnFormat"] = "json",
                ["records[0]"] = externalId,
                ["fields[0]"] = "record_id"
            });
            using var response = await _httpClient.PostAsync("", content);
            response.EnsureSuccessStatusCode();
            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            if (document.RootElement.ValueKind != JsonValueKind.Array)
                throw new InvalidOperationException("Unexpected REDCap lookup response.");
            foreach (var record in document.RootElement.EnumerateArray())
            {
                if (record.GetProperty("record_id").GetString() == externalId)
                    return true;
                throw new InvalidOperationException("REDCap returned an unexpected record ID.");
            }
            return false;
        }

        public override async Task<ExternalProjectResult<ProjectRecord>> UpdateProjectAsync(string externalId, ProjectRecord model)
        {
            return await Task.FromResult(new ExternalProjectResult<ProjectRecord>() { Success = false });
        }

        public override async Task<ProjectRecord?> GetProjectAsync(string externalId)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(externalId);

            var parameters = new Dictionary<string, string>
            {
                { "token", _options.AccessToken! },
                { "content", "record" },
                { "action", "export" },
                { "format", "json" },
                { "type", "flat" },
                { "rawOrLabel", "raw" },
                { "rawOrLabelHeaders", "raw" },
                { "exportCheckboxLabel", "false" },
                { "exportSurveyFields", "false" },
                { "exportDataAccessGroups", "false" },
                { "returnFormat", "json" },
                { "records", externalId },
                { "fields", string.Join(",", RedCapHelper.ToPropertiesJsonArray())
                },
                { "forms", string.Join(",", new List<string> { "neues_projekt", "workflow" }) }
            };

            var content = new FormUrlEncodedContent(parameters);

            var response = await _httpClient.PostAsync("", content);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("Upload-Result: {ErrorContent}", errorContent);

                return await Task.FromResult<ProjectRecord?>(null);
            }

            var json = await response.Content.ReadAsStringAsync();
            var records = JsonSerializer.Deserialize<List<ProjectRecord>>(json, _jsonSerializerOptions);

            return records != null && records.Count > 0 ? records[0] : null;
        }
        public async Task<string> GetSurveyLinkAsync(string externalId, string instrument)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(externalId);

            var parameters = new Dictionary<string, string>
            {
                { "token", _options.AccessToken! },
                { "content", "surveyLink" },
                { "instrument", instrument }, // { "instrument", "redirect_bestehendes_projekt" or "neues_projekt"},
                { "format", "json" },
                { "returnFormat", "json" },
                { "record", externalId },
            };

            using var content = new FormUrlEncodedContent(parameters);
            using var response = await _httpClient.PostAsync("", content);
            response.EnsureSuccessStatusCode();
            var link = (await response.Content.ReadAsStringAsync()).Trim();
            if (link.StartsWith('"'))
                link = JsonSerializer.Deserialize<string>(link) ?? string.Empty;
            if (!Uri.TryCreate(link, UriKind.Absolute, out var uri)
                || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
                throw new InvalidOperationException("REDCap returned an invalid survey link.");
            return link;
        }

        public override string GetProjectUrl(string externalId)
        {
            return GetSurveyLinkAsync(externalId, "neues_projekt").Result;
        }

        public override string GetProjectUrl(string externalId, string area)
        {
            return GetSurveyLinkAsync(externalId, "redirect_bestehendes_projekt").Result;
        }

        public override async Task<ProjectRecord?> FindProjectAsync(string search)
        {
            return await GetProjectAsync(search);
        }

        public async Task<bool> UploadFileAsync(string externalId, string fieldName, string filePath)
        {
            using var form = new MultipartFormDataContent
            {
                { new StringContent(_options.AccessToken!), "token" },
                { new StringContent("file"), "content" },
                { new StringContent("import"), "action" },
                { new StringContent(externalId), "record" },
                { new StringContent(fieldName), "field" },
                // Nur für Longitudinal-Projekte nötig:
                // { new StringContent("event_name"), "event" },
                { new StreamContent(System.IO.File.OpenRead(filePath)), "file", Path.GetFileName(filePath) }
            };

            return await UploadAsync(form);
        }

        public async Task<bool> UploadFileAsync(string externalId, string fieldName, byte[] fileBytes, string fileName)
        {
            using var form = new MultipartFormDataContent
            {
                { new StringContent(_options.AccessToken!), "token" },
                { new StringContent("file"), "content" },
                { new StringContent("import"), "action" },
                { new StringContent(externalId), "record" },
                { new StringContent(fieldName), "field" },
                // Nur für Longitudinal-Projekte nötig:
                // { new StringContent("event_name"), "event" },
                { new StreamContent(new MemoryStream(fileBytes)), "file", fileName }
            };

            return await UploadAsync(form);
        }

        private async Task<bool> UploadAsync(MultipartFormDataContent content)
        {
            var response = await _httpClient.PostAsync("", content);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("Upload-Result: {ErrorContent}", errorContent);

                return await Task.FromResult(false);
            }

            var result = await response.Content.ReadAsStringAsync();
            _logger.LogInformation("Upload-Result: {ErrorContent}", result);

            return await Task.FromResult(true);
        }
    }
}
