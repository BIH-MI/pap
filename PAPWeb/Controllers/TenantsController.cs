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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using PAP.Domain.Models.Identity;
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Models.ViewModels.Tenant;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Tenant;

namespace PAP.Web.Controllers
{
    public class TenantsController(TenantManager tenantManager, IMapper mapper, IStringLocalizer<Resource> localizer) : BaseController<TenantsController>
    {
        // GET: Tenants
        [Permission(PAPPermissions.ViewTenants)]
        public async Task<IActionResult> Index()
        {
            return tenantManager.Store is not null ?
                        View(await tenantManager.GetAllAsync()) :
                        Problem("Entity set 'Tenants'  is null.");
        }

        // GET: Tenants/Create
        [Permission(PAPPermissions.CreateTenants)]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tenants/Create
        [HttpPost]
        [Permission(PAPPermissions.CreateTenants)]
        public async Task<IActionResult> Create([Bind("Name")] ApplicationTenant applicationTenant)
        {
            if (ModelState.IsValid)
            {
                var result = await tenantManager.AddAsync(applicationTenant);
                if (result != null)
                {
                    this.AddNotification(localizer["TenantCreated"], NotificationType.Success);
                }
                else
                {
                    this.AddNotification(localizer["TenantCreationError"], NotificationType.Alert);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Tenants/Edit/5
        [Permission(PAPPermissions.UpdateTenants)]
        public async Task<IActionResult> Edit(string id)
        {
            if (id is null || tenantManager.Store is null)
            {
                return NotFound();
            }

            var applicationTenant = await tenantManager.GetByIdAsync(id);
            if (applicationTenant is null)
            {
                return NotFound();
            }

            return View(mapper.Map<ApplicationTenant, EditTenantViewModel>(applicationTenant));
        }

        // POST: Tenants/Edit/5
        [HttpPost]
        [Permission(PAPPermissions.UpdateTenants)]
        public async Task<IActionResult> Edit(string id, EditTenantViewModel editTenantViewModel)
        {
            if (id != editTenantViewModel.Id)
            {
                return NotFound();
            }

            var applicationTenant = await tenantManager.GetByIdAsync(id);
            if (applicationTenant is null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await tenantManager.UpdateAsync(mapper.Map(editTenantViewModel, applicationTenant));
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    throw new DbUpdateConcurrencyException(ex.Message, ex.InnerException);
                }

                this.AddNotification(localizer["RoleEdited"], NotificationType.Success);

                return RedirectToAction(nameof(Index));
            }

            return View(editTenantViewModel);
        }
    }
}