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
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PAP.Web.Models.ViewModels.User;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Role;

namespace PAP.Web.Controllers
{
    public class PermissionController(
        PermissionManager permissionManager, 
        RoleManager roleManager,
        ILogger<PermissionController> logger) : BaseController<PermissionController>(logger)
    {
        // GET: Permission/Edit/roleName
        [Authorize(Policy = SystemAdminRequirement.PolicyName)]
        [Permission(LegacyPermissions.UpdatePermissions)]
        public async Task<IActionResult> Edit(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                return NotFound();
            }

            var applicationRole = await roleManager.FindByNameAsync(roleName);
            if (applicationRole is null)
            {
                return NotFound();
            }

            var permissions = await permissionManager.GetPermissionsAsync(roleName);

            ManageRolePermissionsViewModel model = new()
            {
                RoleName = roleName,
                // catalog order groups the permissions by resource; legacy claims of the role are not shown
                RolePermissions = [.. permissionManager.GetPermissions().Select(p =>
                new RolePermissionsViewModel() { PermissionName = p, Selected = permissions.Any(rp => rp.Equals(p)) })],
            };

            return View(await Task.FromResult(model));
        }

        // POST: Permission/Edit/5
        [HttpPost]
        [Authorize(Policy = SystemAdminRequirement.PolicyName)]
        [Permission(LegacyPermissions.UpdatePermissions)]
        public async Task<IActionResult> Edit(string id, ManageRolePermissionsViewModel manageRolePermissionsViewModel)
        {
            if (id != manageRolePermissionsViewModel.RoleName)
            {
                return NotFound();
            }

            var applicationRole = await roleManager.FindByNameAsync(id);
            if (applicationRole is null)
            {
                return NotFound();
            }

            // only catalog permissions can be granted (BR-044); legacy claims of the role stay untouched until P5
            if (manageRolePermissionsViewModel.RolePermissions is null
                || manageRolePermissionsViewModel.RolePermissions.Any(p => !PAPPermissions.IsValidPermission(p.PermissionName)))
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await permissionManager.RemoveFromPermissionAsync(
                        id,
                        manageRolePermissionsViewModel.RolePermissions.Where(r => !r.Selected).Select(p => p.PermissionName));
                    await permissionManager.AddToPermissionAsync(
                        id,
                        manageRolePermissionsViewModel.RolePermissions.Where(r => r.Selected).Select(p => p.PermissionName));
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    throw new DbUpdateConcurrencyException(ex.Message, ex.InnerException);
                }
            }

            return RedirectToAction("Index", "Roles");
        }
    }
}