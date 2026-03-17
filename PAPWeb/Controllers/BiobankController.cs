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

using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Models.ViewModels.Abstraction;
using PAP.Web.Models.ViewModels.Material;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Filters;
using PAP.Web.Shared.Person;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Requests;
using PAP.Web.Shared.Tenant;
using PAP.Web.Shared.User;

namespace PAP.Web.Controllers
{
    // module biobank
    public class BiobankController(
        IMapper mapper, 
        RequestManager requestManager, 
        ProjectManager projectManager,
        ILogger<BiobankController> logger) : BaseController<BiobankController>(logger)
    {
        // GET: BiobankController/GetMaterialRow/3
        public async Task<PartialViewResult> GetMaterialRow(CreateMaterialFormViewModel model)
        {
            var m = mapper.Map<CreateMateriaListViewModel>(model);
            m.MaterialName = (await requestManager.GetMaterialAsync(model.SelectedMaterialID))?.Name ?? string.Empty;
            m.MaterialDescription = (await requestManager.GetMaterialAsync(model.SelectedMaterialID))?.Description ?? string.Empty;
            if (model.SelectedDiseaseID.HasValue && model.SelectedDiseaseID.Value > 0)
            {
                m.DiseaseName = (await requestManager.GetDiseaseAsync(model.SelectedDiseaseID.Value))?.Name;
                m.DiseaseDescription = (await requestManager.GetDiseaseAsync(model.SelectedDiseaseID.Value))?.Description ?? string.Empty;
            }

            if (model.SelectedAliquotUnitID.HasValue)
            {
                var unit = (await requestManager.GetAliquotUnitsAsync()).FirstOrDefault(u => u.Id == model.SelectedAliquotUnitID);
                m.AliquotUnitName = unit?.Name ?? string.Empty;
            }

            m.Added = true;

            return PartialView("Shared/_createMaterialRow", m);
        }

        // GET: BiobankController/DeleteMaterial/3
        [TypeFilter<ProjectFoundFilter>(Arguments = ["id"])]
        public async Task<ActionResult> DeleteMaterial(int id)
        {
            var req = await requestManager.GetMaterialRequestsForProjectAsync(id);
            if (req != null)
            {
                return Ok(await requestManager.DeleteMaterialRequestsByIdAsync(id) == 1);
            }
            else
            {
                return Ok(false);
            }
        }

        // GET: BiobankController/Create
        [TypeFilter<ProjectFoundFilter>(Arguments = ["id"])]
        [TypeFilter<ProjectOwnerFilter>(Arguments = ["id"])]
        [Permission(PAPPermissions.CreateRequests, Tenants = [TenantManager.TENANT_BIOBANK])]
        public async Task<ActionResult> Create(int id)
        {
            var project = await projectManager.GetAsync(id);
            var materialListRequests = await requestManager.GetMaterialListRequestsForProjectAsync(project!.ID, RequestStatus.Created, RequestStatus.Requested);
            var firstFileName = materialListRequests?.FirstOrDefault()?.File.FileName ?? string.Empty;

            var m = new CreateMaterialViewModel()
            {
                ID = project.ID,
                Name = project.Name,
                PublicID = project.PublicID,
                SampleFileName = firstFileName,
                CreateMaterialForm = new CreateMaterialFormViewModel()
                {
                    Materials = mapper.Map<Dictionary<string, int>>(await requestManager.GetMaterialsAsync()),
                    AliquotUnits = mapper.Map<Dictionary<string, int>>(await requestManager.GetAliquotUnitsAsync()),
                },
                AddedMaterials = mapper.Map<List<CreateMateriaListViewModel>>(await requestManager.GetMaterialRequestsForProjectAsync(project.ID))
            };
            return View(m);
        }

        // POST: BiobankController/Create
        [HttpPost]
        [TypeFilter<ProjectFoundFilter>(Arguments = ["id"])]
        [TypeFilter<ProjectOwnerFilter>(Arguments = ["id"])]
        [TypeFilter<ProjectStatusFilter>(Arguments = ["id", ProjectStatus.Draft])]
        [Permission(PAPPermissions.CreateRequests, Tenants = [TenantManager.TENANT_BIOBANK])]
        public async Task<ActionResult> Create(
            int id,
            CreateMaterialViewModel model,
            [FromServices] IValidator<CreateMateriaListViewModel> validator,
            [FromServices] IStringLocalizer<Resource> localizer,
            [FromServices] TenantManager tenantManager)
        {
            var addedMaterials = model.AddedMaterials;
            var project = await projectManager.GetAsync(id);
            var tenant = await tenantManager.GetByIdAsync(project!.Tenant);

            var validatorFired = addedMaterials.Any(m => !validator.Validate(m).IsValid);

            if (validatorFired || !ModelState.IsValid)
            {
                var a = addedMaterials.Select(m => validator.Validate(m)).FirstOrDefault(v => !v.IsValid);
                var additionalMessage = a != null ? a.Errors[0].ErrorMessage : string.Empty;
                var message = localizer["MessageNoMaterials"] + Environment.NewLine + additionalMessage;
                this.AddNotification(message, NotificationType.Warning);
                return RedirectToAction("Create", TenantManager.TENANT_BIOBANK, new { id });
            }

            // get already requested materials to delete for edit scenario
            var ids = addedMaterials.Select(a => a.RequestId);
            var alreadyRequestedRemove = project.MaterialRequests.Where(m => m.Status == RequestStatus.Requested && !ids.Contains(m.ID));
            foreach (var item in alreadyRequestedRemove)
            {
                await requestManager.DeleteMaterialRequestsByIdAsync(item.ID);
            }

            if (alreadyRequestedRemove.Any()) this.AddNotification(localizer["MessageMaterialDeleted"], NotificationType.Info);

            var materialListRequests = await requestManager.GetMaterialListRequestsForProjectAsync(project.ID, RequestStatus.Created, RequestStatus.Requested);

            /** Redirect to Action if no Materials have been added **/
            var noFileProvided = model.SampleFile == null && string.IsNullOrEmpty(model.SampleFileName);
            var noMaterialRequests = materialListRequests.Count < 1;

            if (addedMaterials.Count == 0 && noFileProvided && noMaterialRequests)
            {
                this.AddNotification(localizer["MessageNoMaterials"], NotificationType.Info);

                if (tenant?.Name == TenantManager.TENANT_BIODIZ)
                {
                    return RedirectToAction("Create", TenantManager.TENANT_DIZ, new { id });
                }

                return RedirectToAction("Details", "Project", new { id });
            }


            /** add a file to project **/
            if (model.SampleFile != null)
            {

                // check if there was a file before
                if (materialListRequests.FirstOrDefault() != null)
                {
                    // delete the old
                    await requestManager.DeleteMaterialListRequestAsync(materialListRequests[0].ID);
                }
                int fileId = await projectManager.AddFile(project, project.Requester.ID, FileType.MaterialList, model.SampleFile);

                await requestManager.AddMaterialListRequestAsync(project.ID, new MaterialListRequest()
                {
                    Project = project,
                    FileId = fileId
                });
            }
            else if (string.IsNullOrWhiteSpace(model.SampleFileName) && !noMaterialRequests)
            {
                // just delete the existing
                await requestManager.DeleteMaterialListRequestAsync(materialListRequests[0].ID);
                this.AddNotification(localizer["MessageMaterialDeleted"], NotificationType.Info);
            }

            /** Add materials to project **/
            foreach (var item in addedMaterials.Where(r => r.Status == RequestStatus.Created.GetDisplayName()))
            {
                if (!item.Added) continue;
                var materialRequest = mapper.Map<MaterialRequest>(item);

                if (item.SelectedDiseaseID.HasValue && item.SelectedDiseaseID.Value > 0)
                {
                    var disease = await requestManager.GetDiseaseAsync(item.SelectedDiseaseID.Value);

                    if (disease is not null)
                    {
                        materialRequest.Disease = disease;
                    }
                }
                if (item.SelectedAliquotUnitID.HasValue && item.AliquotAmount > 0)
                {
                    materialRequest.Quantity = await requestManager.GetAliquotUnitAsync(item.SelectedAliquotUnitID.Value);
                }

                materialRequest.Material = await requestManager.GetMaterialAsync(item.SelectedMaterialID) ?? new();

                await requestManager.AddMaterialRequestAsync(id, materialRequest);
            }

            this.AddNotification(localizer["MessageMaterialsCreated"], NotificationType.Success);

            if (tenant != null && tenant.Name.Equals(TenantManager.TENANT_BIODIZ))
            {
                return RedirectToAction("Create", TenantManager.TENANT_DIZ, new { id });
            }

            return RedirectToAction("Details", "Project", new { id });
        }

        // GET: BiobankController/Dieseases
        public async Task<IActionResult> Diseases(string search, [FromServices] RequestManager requestManager)
        {
            var diseases = await requestManager.GetDiseasesAsync();
            if (!string.IsNullOrEmpty(search))
            {
                var data = diseases.Where(a => a.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || a.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
                var result = mapper.Map<Dictionary<string, int>>(data.Take(13).ToList().AsReadOnly());

                return Json(result.Select(r => new { id = r.Value, value = r.Key }));
            }
            else
            {
                var diesesToTake = diseases.Take(10).ToList();
                var firstD = diseases.First(d => d.Name.Equals("R69"));
                diesesToTake.Insert(0, firstD);

                var result = mapper.Map<Dictionary<string, int>>(diesesToTake.AsReadOnly());

                return Json(result.Select(r => new { id = r.Value, value = r.Key }));
            }
        }

        // GET: BiobankController/Edit/5
        [TypeFilter<ProjectFoundFilter>(Arguments = ["id"])]
        [TypeFilter<AssignedCoordinatorFilter>(Arguments = ["id"])]
        [Permission(PAPPermissions.CreateAbstractions, Tenants = [TenantManager.TENANT_BIOBANK])]
        public async Task<ActionResult> CreateAbstraction(int id)
        {
            var project = await projectManager.GetAsync(id);
            var m = new CreateMaterialAbstractionViewModel()
            {
                ID = project!.ID,
                Name = project.Name,
                PublicID = project.PublicID,
                Abstraction = new CreateMaterialFormViewModel()
                {
                    Diseases = mapper.Map<Dictionary<string, int>>(await requestManager.GetDiseasesAsync()),
                    Materials = mapper.Map<Dictionary<string, int>>(await requestManager.GetMaterialsAsync()),
                    AliquotUnits = mapper.Map<Dictionary<string, int>>(await requestManager.GetAliquotUnitsAsync()),
                },
                AddedMaterials = mapper.Map<List<CreateMateriaListViewModel>>(project.OpenMaterialRequests)
            };
            return View(m);
        }

        // POST: BiobankController/CreateAbstraction/5
        [HttpPost]
        [TypeFilter<ProjectFoundFilter>(Arguments = ["id"])]
        [TypeFilter<AssignedCoordinatorFilter>(Arguments = ["id"])]
        [Permission(PAPPermissions.CreateAbstractions, Tenants = [TenantManager.TENANT_BIOBANK])]
        public async Task<ActionResult> CreateAbstraction(
            int id,
            [Bind("MaterialRequestViewModel")] IEnumerable<CreateMateriaListViewModel> addedMaterials,
            IFormFile ReportFile,
            [FromServices] IStringLocalizer<Resource> localizer,
            [FromServices] UserManager userManager,
            [FromServices] PersonManager personManager,
            [FromServices] TenantManager tenantManager)
        {
            var project = await projectManager.GetAsync(id);
            var tenant = await tenantManager.GetByIdAsync(project!.Tenant);

            var user = await userManager.FindByEmailAsync(User?.Identity!.Name!);
            var person = await personManager.GetByUserIdAsync(user!.Id);

            if (ReportFile != null)
            {
                var reportUpload = await projectManager.AddAbstractionReport(project, person!.ID, ReportFile);
                if (reportUpload) this.AddNotification(localizer["Report"] + " " + localizer["Added"], NotificationType.Success);
            }

            var requestsNotAvailable = project.OpenMaterialRequests.Where(s => !addedMaterials.Any(m => m.RequestId == s.ID));
            var requestsAvailable = project.OpenMaterialRequests.Where(s => addedMaterials.Any(m => m.RequestId == s.ID));

            /** Add abstractions to project **/
            foreach (var item in addedMaterials)
            {
                var materialAbstraction = mapper.Map<MaterialAbstraction>(item);

                if (item.SelectedDiseaseID.HasValue)
                {
                    materialAbstraction.Disease = await requestManager.GetDiseaseAsync(item.SelectedDiseaseID.Value);
                }
                else
                {
                    materialAbstraction.Disease = null;
                }
                materialAbstraction.Material = await requestManager.GetMaterialAsync(item.SelectedMaterialID) ?? new();

                await requestManager.AddMaterialAbstractionAsync(id, materialAbstraction);
            }

            /** Complete materials and project**/
            foreach (var item in requestsNotAvailable)
            {
                await requestManager.SetMaterialRequestStatusAsync(item.ID, RequestStatus.NotAvailable);
            }

            /** Complete materials and project**/
            foreach (var item in requestsAvailable)
            {
                await requestManager.SetMaterialRequestStatusAsync(item.ID, RequestStatus.Delivered);
            }
            this.AddNotification(localizer["Abstractions"] + " " + localizer["Created"], NotificationType.Success);

            if (tenant != null && tenant.Name.Equals(TenantManager.TENANT_BIODIZ))
            {
                return RedirectToAction("CreateAbstraction", TenantManager.TENANT_DIZ, new { id });
            }

            return RedirectToAction("Details", "Project", new { id = project.ID });
        }
    }
}