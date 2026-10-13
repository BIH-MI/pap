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

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Shared.Authorization;

namespace PAP.Web.Shared.Projects
{
    public static class ProjectAttachmentAccess
    {
        public static async Task<bool> CanViewAsync(Project project, ClaimsPrincipal user, IAuthorizationService authorization) =>
            await authorization.AuthorizePermissionAsync(user, PAPPermissions.UpdateAllProjects, project.Tenant)
            && await authorization.AuthorizePermissionAsync(user, PAPPermissions.ViewFiles, project.Tenant);

        public static async Task<bool> CanManageAsync(Project project, ClaimsPrincipal user, IAuthorizationService authorization) =>
            project.Assigned
            && !string.IsNullOrWhiteSpace(user.Identity?.Name)
            && project.Coordinators.Any(c => string.Equals(c?.Email, user.Identity.Name, StringComparison.OrdinalIgnoreCase))
            && await CanViewAsync(project, user, authorization)
            && await authorization.AuthorizePermissionAsync(user, PAPPermissions.CreateFiles, project.Tenant);
    }
}
