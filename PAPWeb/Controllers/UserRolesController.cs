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
using PAP.Domain.Models.Identity;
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
        RoleAssignmentPolicy roleAssignmentPolicy,
        IStringLocalizer<Resource> localizer,
        ILogger<UserRolesController> logger) : BaseController<UserRolesController>(logger)
    {
        // GET: UserRoles/Edit/5
        [Permission(PAPPermissions.Users.AssignRoles)]
        public async Task<IActionResult> Edit(string id, [FromServices] IAuthorizationService _authService)
        {
            if (id is null || userManager.Users is null || roleManager.Roles is null)
            {
                return UserNotFound();
            }

            var applicationUser = await userManager.FindByIdAsync(id);
            if (applicationUser is null)
            {
                return UserNotFound();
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
            model.AssignableRoleIds = [.. model.AvailableRoles.Select(r => r.RoleId)];

            if (!await _authService.IsSystemAdminAsync(User))
            {
                // offer only the tenants and roles the current user may manage; the POST checks each change again
                var tenantsCurrentUser = User.GetTenantsWithAnyPermission(PAPPermissions.Users.AssignRoles);
                model.Tenants = [.. model.Tenants.Where(t => tenantsCurrentUser.Contains(t.TenantId) && t.SelectedRoleIds.Count != 0)];

                var roles = await roleManager.Roles.ToListAsync();
                var assignable = new HashSet<string>();
                foreach (var role in roles)
                {
                    foreach (var tenant in model.Tenants)
                    {
                        if (await roleAssignmentPolicy.CanAssignAsync(User, applicationUser.Id, role, tenant.TenantId))
                        {
                            assignable.Add(role.Id);
                            break;
                        }
                    }
                }
                // roles assigned but not assignable stay listed (locked) so that the POST keeps them
                model.AssignableRoleIds = assignable;
            }

            return View(model);
        }

        // POST: UserRoles/Edit/5
        [HttpPost]
        [Permission(PAPPermissions.Users.AssignRoles)]
        public async Task<IActionResult> Edit(
            string id,
            ManageUserRoleViewModel manageUserRoleViewModel,
            [FromServices] IAuthorizationService _authService)
        {
            if (id != manageUserRoleViewModel.UserId)
            {
                return UserNotFound();
            }

            var applicationUser = await userManager.FindByIdAsync(id);
            if (applicationUser == null)
            {
                return UserNotFound();
            }

            if (!await _authService.IsSystemAdminAsync(User))
            {
                var tenantsCurrentUser = User.GetTenantsWithAnyPermission(PAPPermissions.Users.AssignRoles);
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

                    // determine all changes and check each role in its tenant before changing anything
                    var changes = new List<(string TenantId, List<ApplicationRole> Add, List<ApplicationRole> Remove)>();
                    foreach (var item in manageUserRoleViewModel.Tenants)
                    {
                        var existingRoles = await userRoleTenantManager.GetRolesForUserInTenantAsync(applicationUser.Id, item.TenantId);
                        var selectedRoleIds = item.SelectedRoleIds ?? [];

                        var rolesToRemove = existingRoles.Where(r => !selectedRoleIds.Contains(r.Id)).ToList();
                        var rolesToAdd = new List<ApplicationRole>();
                        foreach (var roleId in selectedRoleIds.Except(existingRoles.Select(r => r.Id)))
                        {
                            var role = await roleManager.FindByIdAsync(roleId);
                            if (role is null)
                                return BadRequest();
                            rolesToAdd.Add(role);
                        }

                        foreach (var role in rolesToAdd.Concat(rolesToRemove))
                        {
                            if (!await roleAssignmentPolicy.CanAssignAsync(User, applicationUser.Id, role, item.TenantId))
                                return Forbid();
                        }

                        changes.Add((item.TenantId, rolesToAdd, rolesToRemove));
                    }

                    foreach (var (tenantId, rolesToAdd, rolesToRemove) in changes)
                    {
                        foreach (var role in rolesToAdd)
                        {
                            await userRoleTenantManager.AssignRoleByIdToUserInTenantAsync(applicationUser.Id, role.Id, tenantId);
                        }

                        foreach (var role in rolesToRemove)
                        {
                            await userRoleTenantManager.RemoveRoleFromUserInTenantAsync(applicationUser.Id, role.Name!, tenantId);
                        }
                    }

                    // the changed rights apply with the next request of the user (effective access cache)
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    throw new DbUpdateConcurrencyException(ex.Message, ex.InnerException);
                }
            }

            this.AddNotification(localizer["MessageRolesAssigned"], NotificationType.Success);

            return RedirectToAction("Index", "Users");
        }

        // a user outside the own tenants is reported like a missing one, as a notification instead of a 404 page
        private RedirectToActionResult UserNotFound()
        {
            this.AddNotification(localizer["MessageUserNotFound"], NotificationType.Warning);
            return RedirectToAction(nameof(UsersController.Index), "Users");
        }
    }
}