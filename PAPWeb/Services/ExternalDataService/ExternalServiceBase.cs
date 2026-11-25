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

using PAP.Web.Models.ExtDataService;

namespace PAP.Web.Services.ExternalDataService
{
    public abstract class ExternalServiceBase<TCreate, TUpdate, TGet> : IExternalService<TCreate, TUpdate, TGet>
    {
        protected readonly HttpClient _httpClient;
        protected readonly string _baseUrl;
        protected readonly string? _pathSegment;
        protected readonly ILogger _logger;
        protected readonly ExternalDataServiceOptions _options;

        protected ExternalServiceBase(HttpClient httpClient, ExternalDataServiceOptions options, ILoggerFactory loggerFactory)
        {
            _httpClient = httpClient;
            _baseUrl = options.BaseUrl;
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _pathSegment = options.PathSegment?.Trim('/');
            _options = options;
            _logger = loggerFactory.CreateLogger(GetType());

            _httpClient.Timeout = TimeSpan.FromSeconds(7);
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", options.AccessToken);
        }

        public abstract Task<ExternalProjectResult<TGet>> CreateProjectAsync(TCreate model);

        public abstract Task<TGet?> GetProjectAsync(string externalId);

        public abstract Task<TGet?> FindProjectAsync(string search);

        public abstract Task<ExternalProjectResult<TGet>> UpdateProjectAsync(string externalId, TUpdate model);

        public abstract string GetProjectUrl(string externalId);

        public virtual string GetProjectApiUrl(string externalId)
        {
            if (string.IsNullOrEmpty(_pathSegment))
                return $"{_httpClient.BaseAddress}{externalId}";

            return $"{_httpClient.BaseAddress}{_pathSegment}/{externalId}";
        }

        public virtual string GetProjectUrl(string externalId, string area)
        {
            return string.Empty;
        }
    }
}