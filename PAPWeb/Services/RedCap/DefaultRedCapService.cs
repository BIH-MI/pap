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
using PAP.Web.Models.RedCap;
using PAP.Web.Services.ExternalDataService;

namespace PAP.Web.Services.RedCap
{
    public class DefaultRedCapService(HttpClient httpClient, IOptionsSnapshot<Dictionary<string, ExternalDataServiceOptions>> options, ILoggerFactory loggerFactory) : ExternalServiceBase<ProjectRecord, ProjectRecord, ProjectRecord>(httpClient, options.Value.GetValueOrDefault("Redcap") ?? new ExternalDataServiceOptions { BaseUrl = "http://localhost/" }, loggerFactory), IExternalFileUploadService
    {
        public override async Task<ExternalProjectResult<ProjectRecord>> CreateProjectAsync(ProjectRecord model)
        {
            return await Task.FromResult(new ExternalProjectResult<ProjectRecord>() { Success = false, ErrorMessage = "No service available" });
        }

        public override async Task<ExternalProjectResult<ProjectRecord>> UpdateProjectAsync(string externalId, ProjectRecord model)
        {
            return await Task.FromResult(new ExternalProjectResult<ProjectRecord>() { Success = false, ErrorMessage = "No service available" });
        }

        public override Task<ProjectRecord?> GetProjectAsync(string externalId)
        {
            return Task.FromResult<ProjectRecord?>(null);
        }

        public override string GetProjectUrl(string externalId)
        {
            return string.Empty;
        }

        public override async Task<ProjectRecord?> FindProjectAsync(string search)
        {
            return await Task.FromResult<ProjectRecord?>(null);
        }

        public async Task<bool> UploadFileAsync(string externalId, string fieldName, string filePath)
        {
            return await Task.FromResult(true);
        }

        public async Task<bool> UploadFileAsync(string externalId, string fieldName, byte[] fileBytes, string fileName)
        {
            return await Task.FromResult(true);
        }
    }
}
