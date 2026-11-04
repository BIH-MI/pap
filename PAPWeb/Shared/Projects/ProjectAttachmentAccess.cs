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
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Shared.Authorization;

namespace PAP.Web.Shared.Projects
{
    public static class ProjectAttachmentAccess
    {
        /// <summary>Read: coordinators' read scope in the project tenant; committee members have no access (F02).</summary>
        public static async Task<bool> CanViewAsync(Project project, ClaimsPrincipal user, IAuthorizationService authorization) =>
            await authorization.AuthorizePermissionInTenantAsync(user, project.Tenant, PAPPermissions.ProjectAttachments.View);

        /// <summary>Upload and delete: assigned coordinator, in every project status except Draft (V08, F03).</summary>
        public static async Task<bool> CanManageAsync(Project project, ClaimsPrincipal user, IAuthorizationService authorization) =>
            project.Assigned
            && project.Status != ProjectStatus.Draft
            && ProjectParticipation.IsCoordinator(project, user)
            && await CanViewAsync(project, user, authorization)
            && await authorization.AuthorizePermissionInTenantAsync(user, project.Tenant, PAPPermissions.ProjectAttachments.Edit);
    }

    public static class ProjectFileAccess
    {
        /// <summary>
        /// Download of a file of its own project. Project attachments follow <see cref="ProjectAttachmentAccess"/>;
        /// request documents are part of the project file: read permission in the project tenant and a relation
        /// to the project or the tenant wide project list.
        /// </summary>
        public static async Task<bool> CanViewAsync(PAPFile file, ClaimsPrincipal user, IAuthorizationService authorization)
        {
            var project = file.Project;
            if (project is null)
                return false;

            if (file.FileType == FileType.ProjectAttachment)
                return await ProjectAttachmentAccess.CanViewAsync(project, user, authorization);

            return await authorization.AuthorizePermissionInTenantAsync(user, project.Tenant, PAPPermissions.Projects.View)
                && (ProjectParticipation.IsParticipant(project, user)
                    || await authorization.AuthorizePermissionInTenantAsync(user, project.Tenant, PAPPermissions.Projects.ListTenant));
        }
    }
}
