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
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using PAP.Domain.Models.PAP.Request;
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Models.ViewModels.Material;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Filters;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Requests;
using PAP.Web.Shared.Tenant;

namespace PAP.Web.Controllers
{
    // module diz
    public class DIZController(
        IMapper mapper, 
        RequestManager requestManager, 
        ProjectManager projectManager,
        ILogger<DIZController> logger) : BaseController<DIZController>(logger)
    {
        private readonly RequestManager _requestManager = requestManager;
        private readonly ProjectManager _projectManager = projectManager;
        private readonly IMapper _mapper = mapper;

        // GET: DIZController/Create
        [TypeFilter<ProjectFoundFilter>(Arguments = ["id"])]
        [TypeFilter<ProjectOwnerFilter>(Arguments = ["id"])]
        [TypeFilter<ProjectTenantPermissionFilter>(Arguments = ["id", new[] { TenantManager.TENANT_DIZ, TenantManager.TENANT_BIODIZ }, new[] { LegacyPermissions.CreateRequests, LegacyPermissions.UpdateProjects }])]
        [Permission(LegacyPermissions.CreateRequests, LegacyPermissions.UpdateProjects)]
        public async Task<ActionResult> Create(int id)
        {
            var existingRequests = await _requestManager.GetDataRequestsForProjectAsync(id, RequestStatus.Created, RequestStatus.Requested);

            if (existingRequests.Count > 0)
            {
                var dataRequestModel = _mapper.Map<DataRequestViewModel>(existingRequests[0], options => options.SetRequestId(existingRequests[0].ID));

                return View(dataRequestModel);
            }
            else
            {
                var m = new DataRequestViewModel()
                {
                    ProjectId = id,
                };
                return View(m);
            }
        }

        // POST: DIZController/Create
        [HttpPost]
        [TypeFilter<ProjectFoundFilter>(Arguments = ["id"])]
        [TypeFilter<ProjectOwnerFilter>(Arguments = ["id"])]
        [TypeFilter<ProjectTenantPermissionFilter>(Arguments = ["id", new[] { TenantManager.TENANT_DIZ, TenantManager.TENANT_BIODIZ }, new[] { LegacyPermissions.CreateRequests, LegacyPermissions.UpdateProjects }])]
        [Permission(LegacyPermissions.CreateRequests, LegacyPermissions.UpdateProjects)]
        public async Task<ActionResult> Create(int id, DataRequestViewModel model, [FromServices] IStringLocalizer<Resource> localizer)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var project = await _projectManager.GetAsync(id);
            var request = _mapper.Map<DataRequest>(model, options => options.SetRequestId(model.RequestId));

            request.Status = RequestStatus.Requested;
            if (request.ID > 0)
            {
                await _requestManager.UpdateDataRequestAsync(project!.ID, request);
                this.AddNotification(localizer["MessageDataUpdated"], NotificationType.Success);
            }
            else
            {
                await _requestManager.AddDataRequestAsync(project!.ID, request);
                this.AddNotification(localizer["MessageDataCreated"], NotificationType.Success);
            }

            return RedirectToAction("Details", "Project", new { id });
        }

    }
}
