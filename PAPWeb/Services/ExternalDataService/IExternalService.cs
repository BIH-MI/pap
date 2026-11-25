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

namespace PAP.Web.Services.ExternalDataService
{
    public interface IExternalService<TCreate, TUpdate, TGet>
    {
        Task<ExternalProjectResult<TGet>> CreateProjectAsync(TCreate model);
        Task<TGet?> GetProjectAsync(string externalId);
        Task<ExternalProjectResult<TGet>> UpdateProjectAsync(string externalId, TUpdate model);
        Task<TGet?> FindProjectAsync(string search);
        string GetProjectApiUrl(string externalId);
        string GetProjectUrl(string externalId);
        string GetProjectUrl(string externalId, string area);
    }
}