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

using Microsoft.Extensions.Localization;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Request;
using PAP.Resources;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Shared.Tenant;

namespace PAP.Web.Models.Mappers
{
    /// <summary>
    /// The project forms with the parts that need services: the tenant name and the "other centre" entry of the
    /// centre list.
    /// </summary>
    public class ProjectFormMapper(TenantManager tenantManager, IStringLocalizer<Resource> localizer)
    {
        public async Task<EditProjectViewModel> ToEditProjectAsync(Project project)
        {
            var model = ProjectMapper.ToEditProject(project);
            var tenant = await tenantManager.GetByIdAsync(project.Tenant);
            model.Tenant = tenant != null ? tenant.Name : string.Empty;
            model.CentrumsList.Add(OtherCentrum());
            return model;
        }

        public CreateProjectViewModel ToCreateProject(Project project)
        {
            var model = ProjectMapper.ToCreateProject(project);
            model.CentrumsList.Add(OtherCentrum());
            return model;
        }

        private Centrum OtherCentrum() => new() { ID = ProjectMapper.OtherCentrumId, Name = localizer["CentrumOther"] };
    }
}
