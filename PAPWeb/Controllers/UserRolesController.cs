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
using Microsoft.Extensions.Localization;
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Models.ViewModels.User;
using PAP.Web.Shared.Authentication;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Claims;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Role;
using PAP.Web.Shared.Tenant;
using PAP.Web.Shared.User;

namespace PAP.Web.Controllers
{
    public class UserRolesController(
        UserManager userManager,
        RoleManager roleManager,
        IUserRoleTenantManager userRoleTenantManager,
        TenantManager tenantManager,
        ApplicationSignInManager signInManager,
        ILogger<UserRolesController> logger) : BaseController<UserRolesController>(logger)
    {
        // GET: UserRoles/Edit/5
        [Permission(PAPPermissions.UpdateUserRoles, PAPPermissions.UpdateAllUserRoles)]
        public async Task<IActionResult> Edit(string id, [FromServices] IAuthorizationService _authService)
        {
            if (id is null || userManager.Users is null || roleManager.Roles is null)
            {
                return NotFound();
            }

            var applicationUser = await userManager.FindByIdAsync(id);
            if (applicationUser is null)
            {
                return NotFound();
            }

            var tenants = await tenantManager.GetByEmailAsync(applicationUser.Email);

            ManageUserRoleViewModel model = new()
            {
                UserId = applicationUser.Id,
                UserName = applicationUser.UserName,
                Tenants = [.. tenants!.Select(t => new TenantRoleItem
                {
                    TenantId = t.Id,
                    TenantName = t.Name,
                    SelectedRoleIds = [.. userRoleTenantManager.GetRolesForUserInTenantAsync(applicationUser.Id, t.Id).Result.Select(r => r.Id)]
                })],
                AvailableRoles = [.. (await roleManager.Roles.ToListAsync()).Select(r => new RoleOption() { RoleId = r.Id, RoleName = r.Name! })]

            };

            // sensitive roles that can only be assigned by super admin
            var rolesToRemove = await roleManager.Roles
                .Where(r => r.RoleClaims.Any(c => c.ClaimType == PAPClaimTypes.Permission && c.ClaimValue!.EndsWith(PAPPermissions.UpdateAllUserRoles)))
                .Select(r => r.Id)
                .ToListAsync();

            if (!await _authService.AuthorizePermissionAsync(User, PAPPermissions.UpdateAllUserRoles))
            {
                model.AvailableRoles = [.. model.AvailableRoles.Where(r => !rolesToRemove.Contains(r.RoleId))];

                var tenantsCurrentUser = User.GetTenantsWithAnyPermission(PAPPermissions.UpdateUserRoles);
                model.Tenants = [.. model.Tenants.Where(t => tenantsCurrentUser.Contains(t.TenantId) && t.SelectedRoleIds.Count != 0)];
            }

            return View(model);
        }

        // POST: UserRoles/Edit/5
        [HttpPost]
        [Permission(PAPPermissions.UpdateUserRoles, PAPPermissions.UpdateAllUserRoles)]
        public async Task<IActionResult> Edit(
            string id,
            ManageUserRoleViewModel manageUserRoleViewModel,
            [FromServices] IStringLocalizer<Resource> localizer,
            [FromServices] IAuthorizationService _authService)
        {
            if (id != manageUserRoleViewModel.UserId)
            {
                return NotFound();
            }

            var applicationUser = await userManager.FindByIdAsync(id);
            if (applicationUser == null)
            {
                return NotFound();
            }

            var sensitiveRolesToRemove = await roleManager.Roles
                .Where(r => r.RoleClaims.Any(c => c.ClaimType == PAPClaimTypes.Permission && c.ClaimValue!.EndsWith(PAPPermissions.UpdateAllUserRoles)))
                .Select(r => r.Id)
                .ToListAsync();

            if (!await _authService.AuthorizePermissionAsync(User, PAPPermissions.UpdateAllUserRoles))
            {
                manageUserRoleViewModel.AvailableRoles = [.. manageUserRoleViewModel.AvailableRoles.Where(r => !sensitiveRolesToRemove.Contains(r.RoleId))];

                var tenantsCurrentUser = User.GetTenantsWithAnyPermission(PAPPermissions.UpdateUserRoles);
                manageUserRoleViewModel.Tenants = [.. manageUserRoleViewModel.Tenants.Where(t => tenantsCurrentUser.Contains(t.TenantId))];
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (manageUserRoleViewModel.Tenants.Any(r => r.SelectedRoleIds.Count < 1))
                    {
                        this.AddNotification(localizer["MessageUserHasToHaveMinOneRole"], NotificationType.Warning);
                        return RedirectToAction(nameof(UsersController.Edit), "UserRoles", new { id });
                    }

                    foreach (var item in manageUserRoleViewModel.Tenants)
                    {
                        var existingRoles = await userRoleTenantManager.GetRolesForUserInTenantAsync(applicationUser.Id, item.TenantId);

                        var selectedRoleIds = item.SelectedRoleIds ?? [];

                        var rolesToRemove = existingRoles
                            .Where(r => !selectedRoleIds.Contains(r.Id))
                            .Select(r => r.Name)
                            .ToList();

                        var roleIdsToAdd = selectedRoleIds
                            .Except(existingRoles.Select(r => r.Id)).ToList();

                        foreach (var roleId in roleIdsToAdd)
                        {
                            await userRoleTenantManager.AssignRoleByIdToUserInTenantAsync(applicationUser.Id, roleId, item.TenantId);
                        }

                        foreach (var roleName in rolesToRemove)
                        {
                            await userRoleTenantManager.RemoveRoleFromUserInTenantAsync(applicationUser.Id, roleName!, item.TenantId);
                        }
                    }

                    await userManager.UpdateSecurityStampAsync(applicationUser);
                    await signInManager.RefreshSignInAsync(applicationUser); // immediate reload
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    throw new DbUpdateConcurrencyException(ex.Message, ex.InnerException);
                }
            }

            this.AddNotification(localizer["MessageRolesAssigned"], NotificationType.Success);

            return RedirectToAction("Index", "Users");
        }
    }
}