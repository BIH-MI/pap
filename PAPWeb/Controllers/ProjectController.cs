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

using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using PAP.Domain.Models.PAP.Request;
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Models.Mappers;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Services.Common;
using PAP.Web.Services.EmailService;
using PAP.Web.Services.ExternalDataService;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Filters;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Person;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Tenant;
using PAP.Web.Shared.User;

namespace PAP.Web.Controllers
{
    public partial class ProjectController(IStringLocalizer<Resource> localizer,
        ProjectManager projectManager,
        ProjectFormMapper projectFormMapper,
        UserManager userManager,
        PersonManager personManager,
        IAuthorizationService authService,
        ProjectActionEvaluator projectActionEvaluator,
        ILogger<ProjectController> logger) : BaseController<ProjectController>(logger)
    {
        // GET: Project/Initiate
        [Permission(PAPPermissions.Projects.Create)]
        public IActionResult Initiate([FromServices] TenantManager tenantManager)
        {
            var tenantIds = User.GetTenantsWithAnyPermission(PAPPermissions.Projects.Create);
            if (tenantIds.Count < 1) return RedirectToAction(nameof(HomeController.Index), "Home");

            ViewData["usertenants"] = tenantIds.Select(t => tenantManager.GetByIdAsync(t).Result!.Name).ToList();

            return View();
        }

        // GET: Project/Create
        [HttpGet]
        [Permission(PAPPermissions.Projects.Create)]
        public async Task<IActionResult> Create(string module, [FromServices] TenantManager tenantManager)
        {
            var userId = userManager.GetUserId(User);
            var person = await personManager.GetByUserIdAsync(userId!);

            var tenant = await tenantManager.GetByNameAsync(module);

            var hasAccess = person is not null
                            && tenant is not null
                            && await authService.AuthorizePermissionInTenantAsync(User, tenant.Id, PAPPermissions.Projects.Create);

            if (!hasAccess)
            {
                return View("Initiate");
            }

            var model = projectFormMapper.ToCreateProject(new Project());
            model.CentrumsList.InsertRange(0, await projectManager.GetCentrumsAsync());
            model.Tenant = (await tenantManager.GetByNameAsync(module))!.Id;

            return View(model);
        }

        [HttpPost]
        [Permission(PAPPermissions.Projects.Create)]
        public async Task<IActionResult> Create(CreateProjectViewModel model, [FromServices] TenantManager tenantManager)
        {
            if (!ModelState.IsValid)
            {
                var temp = ProjectMapper.FromCreateProject(model);
                model = projectFormMapper.ToCreateProject(temp);
                model.CentrumsList.InsertRange(0, await projectManager.GetCentrumsAsync());

                return View(model);
            }

            var userId = userManager.GetUserId(HttpContext.User);
            var person = await personManager.GetByUserIdAsync(userId!);

            // check if user has tenant to create this project asssociated tenant
            var tenant = await tenantManager.GetByIdAsync(model.Tenant);

            if (person is null || tenant is null)
            {
                return BadRequest($"User {userId} not found.");
            }

            if (!await tenantManager.HasTenantAsync(person.PrincipalId, tenant.Name))
            {
                return View(nameof(Initiate));
            }

            var project = ProjectMapper.FromCreateProject(model);

            project.PublicID = await projectManager.CreateDraftIdAsync(userId!, model.Tenant);
            await projectManager.Create(project, person.ID);

            // description files
            foreach (var file in model.DescriptionFiles)
            {
                await projectManager.AddProjectDescription(project, person.ID, file);
            }

            // ethics vote files
            foreach (var file in model.EthicsCommitteeFiles)
            {
                await projectManager.AddEthicsVote(project, person.ID, file);
            }

            this.AddNotification(localizer["MessageProjectCreate"], NotificationType.Success);

            return RedirectToAction(nameof(Create), tenant.Name, new { id = project.ID });
        }

        // GET: Project/Edit
        [TypeFilter<ProjectOwnerFilter>(Arguments = [nameof(id)])]
        [TypeFilter<ProjectFoundFilter>(Arguments = ["id"])]
        [Permission(PAPPermissions.Projects.Edit)]
        public async Task<IActionResult> Edit(int id, string returnUrl = "~/")
        {
            ViewData["returnUrl"] = returnUrl;

            var project = await projectManager.GetAsync(id);
            var model = await projectFormMapper.ToEditProjectAsync(project!);
            model.CentrumsList.InsertRange(0, await projectManager.GetCentrumsAsync());

            ViewData["id"] = id;

            return View(model);
        }

        // POST: Project/Edit
        [HttpPost]
        [TypeFilter<ProjectOwnerFilter>(Arguments = ["id"])]
        [TypeFilter<ProjectFoundFilter>(Arguments = ["id"])]
        [Permission(PAPPermissions.Projects.Edit)]
        public async Task<IActionResult> Edit(EditProjectViewModel model, int id, string returnUrl = "~/")
        {
            // the proposal PDF of the FDPG import counts for the "text or file" rule; take it from the database, not from the form
            var proposalPdf = (await projectManager.GetAsync(id))?.ProposalPdfFile?.FileName;
            if (model.ProposalPdfFileName != proposalPdf)
            {
                model.ProposalPdfFileName = proposalPdf;
                ModelState.Clear();
                TryValidateModel(model);
            }

            if (!ModelState.IsValid)
            {
                ViewData["returnUrl"] = returnUrl;
                ViewData["id"] = id;

                return View(model);
            }

            var userId = userManager.GetUserId(HttpContext.User);
            var person = await personManager.GetByUserIdAsync(userId!);
            if (person is null)
            {
                return View(model);
            }

            var newValues = ProjectMapper.FromEditProject(model, id);
            var project = await projectManager.EditAsync(id, newValues);

            // add all in file objects, if there is already an equal named file, ignore it
            // description files
            foreach (var file in model.DescriptionFiles.Where(d => !project.DescriptionFiles.Any(f => f.FileName.Equals(d.FileName))))
            {
                await projectManager.AddProjectDescription(project, person.ID, file);
                model.DescriptionFileNames.Add(file.FileName); // for further delete handling of deselected files
            }

            // ethics vote files
            foreach (var file in model.EthicsCommitteeFiles.Where(d => !project.EthicsFiles.Any(f => f.FileName.Equals(d.FileName))))
            {
                await projectManager.AddEthicsVote(project, person.ID, file);
                model.EthicsCommitteeFileNames.Add(file.FileName);  // for further delete handling of deselected files
            }

            // remove not needed files
            var descriptionFilesDelete = project.DescriptionFiles.Where(f => !model.DescriptionFileNames.Exists(d => d.Equals(f.FileName))); // bestand - labels
            var ethicFilesDelete = project.EthicsFiles.Where(f => !model.EthicsCommitteeFileNames.Exists(d => d.Equals(f.FileName))); // bestand - labels

            foreach (var file in descriptionFilesDelete.ToList())
            {
                // delete old file
                await projectManager.DeleteFileAsync(file.ID);
            }

            // ethics vote files
            foreach (var file in ethicFilesDelete.ToList())
            {
                // delete old file
                await projectManager.DeleteFileAsync(file.ID);
            }

            this.AddNotification(localizer["MessageProjectEdit"], NotificationType.Success);

            return RedirectToLocal(returnUrl);
        }

        // GET: Project/Index
        [Permission(PAPPermissions.Projects.View, PAPPermissions.Projects.ListTenant)]
        public async Task<IActionResult> Index(ProjectStatus status, ProjectViewFilter filter)
        {
            var currentUser = await userManager.FindByNameAsync(User?.Identity?.Name!);
            bool canViewAll = await authService.AuthorizePermissionAsync(User!, PAPPermissions.Projects.ListTenant);
            IEnumerable<Project> rawProjects = [];

            if (canViewAll && filter != ProjectViewFilter.My)
            {
                List<string> tenantIdsCoord = User!.GetTenantsWithAnyPermission(PAPPermissions.Projects.ListTenant);

                // coordinator: all projects of the tenant; drafts only of service principals or assigned to him (F05)
                switch (filter)
                {
                    case ProjectViewFilter.All:
                    case ProjectViewFilter.None:
                        var listed = projectManager.GetForCoordinatorList(currentUser!, tenantIdsCoord);
                        if (status != ProjectStatus.Unknown)
                            listed = listed.Where(p => p.Status == status);
                        rawProjects = await listed.ToListAsync();
                        break;
                    case ProjectViewFilter.Assigned:
                        // drafts returned for correction have their own filter (P3)
                        rawProjects = (await projectManager.GetCoordinatedForStatusAsync(currentUser!, ProjectStatus.Unknown, tenantIds: [.. tenantIdsCoord]))
                            .Where(p => !ProjectManager.IsReturnedForCorrection(p));
                        break;
                    case ProjectViewFilter.ReturnedForCorrection:
                        rawProjects = await projectManager.GetReturnedForCorrection(currentUser!, tenantIdsCoord).ToListAsync();
                        break;
                    case ProjectViewFilter.UnAssigned:
                        rawProjects = await projectManager.GetNotCoordinated(tenantIds: [.. tenantIdsCoord], excluded: ProjectStatus.Draft).ToListAsync();
                        break;
                    case ProjectViewFilter.External:
                        rawProjects = await projectManager.GetCoordinatedServicePrincipalProjectsAsync(currentUser!, tenantIds: [.. tenantIdsCoord]);
                        break;
                }
            }
            else
            {
                List<string> tenantIdsRequester = User!.GetTenantsWithAnyPermission(PAPPermissions.Projects.Create);

                // requester: own projects
                if (filter == ProjectViewFilter.My)
                {
                    rawProjects = await projectManager.GetOwnForStatusAsync(currentUser!, status, [.. tenantIdsRequester]);
                }
            }

            /** Mapping **/
            // the related data of all rows in one query instead of loading it per project
            var rows = await projectManager.GetForListAsync(rawProjects);
            var models = ProjectMapper.ToIndexProjects(rows, User!.Identity!.Name!);

            return View(await Task.FromResult(models));
        }

        // POST: ProjectController/DeleteProject/3
        [HttpPost]
        [TypeFilter<ProjectFoundFilter>(Arguments = [nameof(id)])]
        [TypeFilter<ProjectOwnerFilter>(Arguments = [nameof(id)])]
        [Permission(PAPPermissions.Projects.Delete)]
        public async Task<ActionResult> DeleteProject(int id)
        {
            var req = await projectManager.GetAsync(id);

            if (req != null
                && await authService.AuthorizePermissionInTenantAsync(User, req.Tenant, PAPPermissions.Projects.Delete)
                && !req.WasSubmitted // only a draft that was never submitted (P2)
                && req.Requester.PrincipalId == userManager.GetUserId(HttpContext.User)!) // only the requester can delete the project
            {
                return Ok(await projectManager.DeleteProjectByIdAsync(id) > 0);
            }

            return Ok(false);
        }

        // GET: Project/Details/publicId
        [HttpGet("Project/Details/{publicId}")]
        [Permission(PAPPermissions.Projects.View, PAPPermissions.Projects.ListTenant)]
        public async Task<IActionResult> Details(string publicId)
        {
            var project = await projectManager.GetProjectByPublicIdAsync(publicId);
            if (project is null)
            {
                this.AddNotification(localizer["MessageProjectNotFound"], NotificationType.Warning);
                return LocalRedirect("~/Project");
            }

            return RedirectToAction(nameof(Details), new { id = project?.ID });
        }

        // GET: Project/Details/id
        [HttpGet("Project/Details/{id:int}")]
        [TypeFilter<ProjectFoundFilter>(Arguments = [nameof(id)])]

        // See: https://andrewlock.net/using-an-iactionfilter-to-read-action-method-parameter-values-in-asp-net-core-mvc/
        [TypeFilter<AssignedPermissionOwnedFilter>(Arguments = [nameof(id), new[] { PAPPermissions.Projects.ListTenant }])]
        [Permission(PAPPermissions.Projects.View, PAPPermissions.Projects.ListTenant)]
        public async Task<IActionResult> Details(int id, [FromServices] ProjectManager projectManager, string returnUrl = "")
        {
            ViewData["returnUrl"] = returnUrl;

            var project = await projectManager.GetAsync(id);
            var userId = userManager.GetUserId(HttpContext.User);
            var person = await personManager.GetByUserIdAsync(userId!);
            if (person is null)
            {
                this.AddNotification(localizer["MessageProjectAccessNotAuthorized"], NotificationType.Warning);
                return RedirectToLocal(returnUrl);
            }

            var model = ProjectMapper.ToProjectDetails(project!);
            ViewData["StatusTimelineId"] = project!.Timeline
                .OrderByDescending(x => x.CreationDate).ThenByDescending(x => x.ID)
                .Select(x => x.ID).FirstOrDefault();
            model.Actions = await projectActionEvaluator.EvaluateAsync(id, User);
            return View(nameof(Details), model);
        }

        // GET: Project/AssignCoordinators
        [TypeFilter<ProjectFoundFilter>(Arguments = [nameof(id)])]
        [Permission(PAPPermissions.Projects.AssignCoordinators)]
        public async Task<ActionResult> AssignCoordinators(int id, [FromServices] CoordinatorEligibility eligibility)
        {
            var project = await projectManager.GetAsync(id);
            if (!await authService.AuthorizePermissionInTenantAsync(User, project!.Tenant, PAPPermissions.Projects.AssignCoordinators))
                return Forbid();

            var model = ProjectMapper.ToAssignCoordinators(project);
            model.Coordinator = PersonMapper.ToOptions(await eligibility.GetEligibleAsync(project.Tenant));

            return View(model);
        }

        // POST: Project/AssignCoordinators
        // both coordinators are assigned together and only once (V05, first come, first served)
        [HttpPost]
        [TypeFilter<ProjectFoundFilter>(Arguments = [nameof(AssignCoordinatorsProjectViewModel.ID)])]
        [Permission(PAPPermissions.Projects.AssignCoordinators)]
        public async Task<ActionResult> AssignCoordinators(
            AssignCoordinatorsProjectViewModel model,
            [FromServices] CoordinatorEligibility eligibility,
            [FromServices] IEmailService emailService)
        {
            var project = await projectManager.GetAsync(model.ID);
            if (!await authService.AuthorizePermissionInTenantAsync(User, project!.Tenant, PAPPermissions.Projects.AssignCoordinators))
                return Forbid();

            // same eligibility as the selection list, in the tenant of the project
            var eligible = await eligibility.GetEligibleAsync(project.Tenant);
            if (!eligible.Any(p => p.ID == model.SelectedPrimaryCoordinatorID) || !eligible.Any(p => p.ID == model.SelectedSecondaryCoordinatorID))
            {
                ModelState.AddModelError(string.Empty, localizer["AssignFailedUserPermission"]);
            }

            if (!ModelState.IsValid)
            {
                model.Coordinator = PersonMapper.ToOptions(eligible);
                model.Tenant = project.Tenant;
                model.PublicID = project.PublicID;
                model.Name = project.Name;

                return View(model);
            }

            var result = await projectManager.AssignCoordinatorsAsync(project.ID, model.SelectedPrimaryCoordinatorID, model.SelectedSecondaryCoordinatorID);
            if (result != CoordinatorAssignmentResult.Assigned)
            {
                var message = localizer["CoordinatorsAlreadyAssigned"];
                this.AddNotification(message.ResourceNotFound ? localizer["NoChanges"] : message, NotificationType.Warning);
                return RedirectToAction(nameof(Details), new { id = model.ID });
            }

            // inform the coordinators only after the assignment has been committed
            foreach (var coordinator in eligible.Where(p => p.ID == model.SelectedPrimaryCoordinatorID || p.ID == model.SelectedSecondaryCoordinatorID))
            {
                await emailService.InviteCoordinatorProjectAsync(project.Name, project.PublicID, coordinator.Email);
            }

            return RedirectToAction(nameof(Details), new { id = model.ID });
        }

        // POST: the form state (expected status and timeline entry) is mandatory to detect stale requests
        [HttpPost]
        [TypeFilter<ProjectFoundFilter>(Arguments = [nameof(id)])]
        [Permission(PAPPermissions.Projects.Submit, PAPPermissions.Projects.RequestChanges, PAPPermissions.Projects.BeginVote,
            PAPPermissions.Projects.Accept, PAPPermissions.Projects.Reject, PAPPermissions.Projects.Complete,
            PAPPermissions.Projects.Close, PAPPermissions.Projects.Reopen)]
        public async Task<ActionResult> SetStatus(
            int id,
            SetProjectStatusViewModel model,
            [FromServices] ProjectMachine projectMachine,
            [FromServices] ProjectActionEvaluator projectActionEvaluator)
        {
            if (model.ExpectedStatus is null || model.ExpectedTimelineId is null)
                return BadRequest();

            // submitting without the required requests: name what is missing (the action is offered nevertheless)
            if (model.Trigger == ProjectMachine.ProjectTriggers.BeginReview
                && projectMachine.InitializeMachine(id) && projectMachine.InDraft()
                && projectMachine.MissingRequestsMessageKey() is { } missing
                && (await projectActionEvaluator.EvaluateAsync(id, User, HttpContext.RequestAborted))
                    .Any(a => a.Trigger == ProjectMachine.ProjectTriggers.BeginReview))
                return StatusChangeResponse(false, localizer[missing], id);

            var result = await projectManager.TryChangeStatusAsync(id, model, User,
                projectMachine, projectActionEvaluator, HttpContext.RequestAborted);
            return result.Outcome switch
            {
                ProjectStatusChangeOutcome.Changed => StatusChangeResponse(true, localizer["StatusChanged"], id),
                ProjectStatusChangeOutcome.Conflict => StatusChangeResponse(false,
                    ProjectStatusConflict.Describe(result.CurrentStatus!.Value, result.LastChange, localizer), id),
                ProjectStatusChangeOutcome.NotAllowed => StatusChangeResponse(false,
                    ProjectStatusConflict.NotAllowed(result.CurrentStatus!.Value, localizer), id),
                _ => NotFound()
            };
        }

        private ActionResult StatusChangeResponse(bool success, string message, int id)
        {
            this.AddNotification(message, success ? NotificationType.Success : NotificationType.Warning);
            if (Request.Headers.XRequestedWith == "XMLHttpRequest")
                return Json(new { success, message });
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RetryExternalTransfer(int id, ProjectTransferTarget target,
            [FromServices] ProjectExternalTransferService transfers,
            [FromServices] ProjectExternalCardService cards)
        {
            var project = await projectManager.GetAsync(id);
            if (project is null)
                return NotFound();
            if (!await cards.CanManageAsync(project, User))
                return Forbid();
            if (!Enum.IsDefined(target) || !ModelState.IsValid)
                return BadRequest();
            if (!cards.IsEnabled(target))
                return NotFound();
            if (!ProjectExternalTransferService.IsTransferStatusAllowed(project.Status, target))
                return BadRequest();

            var outcome = await transfers.TransferAsync(id, target);
            var card = await cards.GetAsync(id, target, User, outcome);
            if (card is null)
                return BadRequest();
            return PartialView("View/_externalProjectCard", card);
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> ExternalProjectCards(int id,
            [FromServices] ProjectExternalCardService cards)
        {
            var project = await projectManager.GetAsync(id);
            if (project is null)
                return NotFound();
            if (!await cards.CanViewAsync(project, User))
                return Forbid();

            return ViewComponent("ProjectExternalCards", new { projectId = id });
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> ExternalProjectCard(int id, ProjectTransferTarget target,
            [FromServices] ProjectExternalCardService cards)
        {
            if (!Enum.IsDefined(target) || !ModelState.IsValid)
                return BadRequest();
            if (!cards.IsEnabled(target))
                return NotFound();
            var card = await cards.GetAsync(id, target, User);
            if (card is null)
                return Forbid();
            return PartialView("View/_externalProjectCard", card);
        }

        // GET: Project/Attachments/id
        [TypeFilter<ProjectFoundFilter>(Arguments = [nameof(id)])]
        [Permission(PAPPermissions.ProjectAttachments.Edit)]
        public async Task<IActionResult> Attachments(int id, [FromServices] ProjectManager projectManager)
        {
            var project = await projectManager.GetAsync(id);
            if (project is null)
                return NotFound();
            if (!await ProjectAttachmentAccess.CanManageAsync(project, User, authService))
                return Forbid();

            var model = ProjectMapper.ToProjectAttachments(project);
            return View(model);
        }

        /// <summary>
        /// Validates a petname string if it already exists and if it has right format
        /// </summary>
        /// <param name="petname"></param>
        /// <param name="aliasService"></param>
        /// <returns></returns>
        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> IsPetnameAvailable(string PetName, [FromServices] IStringLocalizer<ValidationErrorMessageResource> validationLocalizer, int id = 0)
        {
            if (string.IsNullOrWhiteSpace(PetName))
            {
                return Json(true);
            }

            // normalize
            PetName = PetName.ToLower();

            // validate format: max 20 letters, a-z, 0-9, -
            if (!ProjectPetName.IsValid(PetName))
            {
                return Json(validationLocalizer["PetNameFormat"].Value);
            }

            // Validate if already exists
            var exists = await projectManager.PetnameExistsAsync(PetName, id);

            if (exists)
            {
                return Json(validationLocalizer["PetNameExists"].Value);
            }

            return Json(true);
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction(nameof(Index), nameof(ProjectController), new { area = "" });
            }
        }

    }
}
