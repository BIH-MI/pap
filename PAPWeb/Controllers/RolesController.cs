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

using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using PAP.Domain.Models.Identity;
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Models.ViewModels.User;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Role;
using PAP.Web.Shared.User;

namespace PAP.Web.Controllers
{
    public class RolesController(
        RoleManager roleManager, 
        IMapper mapper, 
        UserManager userManager, 
        IStringLocalizer<Resource> localizer,
        ILogger<RolesController> logger) : BaseController<RolesController>(logger)
    {
        // GET: Roles
        [Permission(LegacyPermissions.ViewRoles)]
        public async Task<IActionResult> Index()
        {
            return roleManager.Roles is not null ?
                        View(await roleManager.Roles.ToListAsync()) :
                        Problem("Entity set 'IdentityContext.Roles'  is null.");
        }

        // GET: Roles/Details/5
        [Permission(LegacyPermissions.ViewRoles)]
        public async Task<IActionResult> Details(string id)
        {
            if (id is null || roleManager.Roles is null)
            {
                return NotFound();
            }

            var applicationRole = await roleManager.FindByIdAsync(id);
            if (applicationRole is null)
            {
                return NotFound();
            }

            return View(mapper.Map<ApplicationRole, RoleViewModel>(applicationRole));
        }

        // GET: Roles/Create
        [Authorize(Policy = SystemAdminRequirement.PolicyName)]
        [Permission(LegacyPermissions.CreateRoles)]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Roles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Policy = SystemAdminRequirement.PolicyName)]
        [Permission(LegacyPermissions.CreateRoles)]
        public async Task<IActionResult> Create([Bind("Description,Id,Name,NormalizedName,ConcurrencyStamp")] ApplicationRole applicationRole)
        {
            if (ModelState.IsValid)
            {
                var result = await roleManager.CreateAsync(applicationRole);
                if (result.Succeeded)
                {
                    this.AddNotification(localizer["RoleCreated"], NotificationType.Success);
                }
                else
                {
                    this.AddNotification(localizer["RoleCreationError"], NotificationType.Alert);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Roles/Edit/5
        [Authorize(Policy = SystemAdminRequirement.PolicyName)]
        [Permission(LegacyPermissions.UpdateRoles)]
        public async Task<IActionResult> Edit(string id)
        {
            if (id is null || roleManager.Roles is null)
            {
                return NotFound();
            }

            var applicationRole = await roleManager.FindByIdAsync(id);
            if (applicationRole is null)
            {
                return NotFound();
            }

            return View(mapper.Map<ApplicationRole, EditRoleViewModel>(applicationRole));
        }

        // POST: Roles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Policy = SystemAdminRequirement.PolicyName)]
        [Permission(LegacyPermissions.UpdateRoles)]
        public async Task<IActionResult> Edit(string id, EditRoleViewModel editRoleViewModel)
        {
            if (id != editRoleViewModel.Id)
            {
                return NotFound();
            }

            var applicationRole = await roleManager.FindByIdAsync(id);
            if (applicationRole is null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await roleManager.UpdateAsync(mapper.Map(editRoleViewModel, applicationRole));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ApplicationRoleExists(applicationRole.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                this.AddNotification(localizer["RoleEdited"], NotificationType.Success);

                return RedirectToAction(nameof(Index));
            }

            return View(editRoleViewModel);
        }

        // GET: Roles/Delete/5
        [Authorize(Policy = SystemAdminRequirement.PolicyName)]
        [Permission(LegacyPermissions.DeleteRoles)]
        public async Task<IActionResult> Delete(string id)
        {
            if (id is null || roleManager.Roles is null)
            {
                return NotFound();
            }

            var applicationRole = await roleManager.FindByIdAsync(id);
            if (applicationRole is null)
            {
                return NotFound();
            }

            return View(applicationRole);
        }

        // POST: Roles/Delete/5
        [HttpPost]
        [ActionName("Delete")]
        [Authorize(Policy = SystemAdminRequirement.PolicyName)]
        [Permission(LegacyPermissions.DeleteRoles)]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (roleManager.Roles is null)
            {
                return Problem("Entity set 'IdentityContext.Roles'  is null.");
            }

            var applicationRole = await roleManager.FindByIdAsync(id);
            if (applicationRole is not null)
            {
                var users = await userManager.GetUsersInRoleAsync(applicationRole.Name!);
                if (users.Count > 0)
                {
                    return Problem("Die Rolle kann nicht gelöscht werden, da diese noch in Verwendung ist.");
                }
                else
                {
                    await roleManager.DeleteAsync(applicationRole);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ApplicationRoleExists(string id)
        {
            return roleManager.FindByIdAsync(id) is not null;
        }
    }
}