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

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PAP.Domain.Models.PAP.Files;
using PAP.Web.Models.ViewModels.File;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Person;
using PAP.Web.Shared.Projects;
using System.Web;

namespace PAP.Web.Controllers
{
    public class FileController(
        PersonManager personManager, 
        ProjectManager projectManager,
        ILogger<FileController> logger) : BaseController<FileController>(logger)
    {
        // GET: FileController/Show/5
        [Permission(PAPPermissions.Projects.View, PAPPermissions.ProjectAttachments.View)]
        public async Task<ActionResult> Show(int id, [FromServices] IAuthorizationService authorization)
        {
            var file = await projectManager.GetFileAsync(id);

            if (file is null)
                return NotFound();

            if (!await ProjectFileAccess.CanViewAsync(file, User, authorization))
                return Forbid();

            return File(file.Content, file.ContentType, HttpUtility.HtmlEncode(file.FileName));
        }

        // POST: FileController/Delete/5
        [HttpPost]
        [Permission(PAPPermissions.ProjectAttachments.Edit)]
        public async Task<IActionResult> Delete(int id, [FromServices] IAuthorizationService authorization)
        {
            var file = await projectManager.GetFileAsync(id);

            if (file is null)
                return NotFound();

            // only project attachments are managed here; request documents are changed through the request forms
            if (file.FileType != FileType.ProjectAttachment)
                return BadRequest();

            if (!await ProjectAttachmentAccess.CanManageAsync(file.Project, User, authorization))
                return Forbid();
            await projectManager.DeleteFileAsync(id);

            return new JsonResult(id);
        }

        // POST: FileController/Create/5
        [HttpPost]
        [Permission(PAPPermissions.ProjectAttachments.Edit)]
        public async Task<ActionResult> Create(int id, AttachmentViewModel model, [FromServices] IAuthorizationService authorization)
        {
            var project = await projectManager.GetAsync(id);
            if (project is null)
                return BadRequest($"Project with id {id} not found.");

            // only project attachments are managed here; request documents are changed through the request forms
            if (model.FileType != FileType.ProjectAttachment)
                return BadRequest();

            if (!await ProjectAttachmentAccess.CanManageAsync(project, User, authorization))
                return Forbid();

            if (User?.Identity?.Name is null) return BadRequest($"User object is null.");

            var person = await personManager.GetByEmailAsync(User.Identity.Name);
            if (person is null)
                return BadRequest($"Person with id {id} not found.");

            int fileId = await projectManager.AddFile(project, person.ID, model.FileType, model.UploadedFile);

            if (model.FileType == Domain.Models.PAP.Files.FileType.ProjectAttachment)
            {
                model.FileName = model.UploadedFile.FileName;
                model.UploadDate = DateTime.UtcNow;
                model.ID = fileId;

                return PartialView("Shared/_attachmentRow", model);
            }

            return new OkResult();
        }

        // GET: File/GetFileLabelPartial
        public PartialViewResult GetFileLabelPartial(FileViewModel model)
        {
            return PartialView("_fileLabel", model);
        }
    }
}
