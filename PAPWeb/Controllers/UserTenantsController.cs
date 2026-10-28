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
using PAP.Web.Extensions;
using PAP.Web.Models.ViewModels.Tenant;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Role;
using PAP.Web.Shared.Tenant;
using PAP.Web.Shared.User;

namespace PAP.Web.Controllers
{
    public class UserTenantsController(
        UserManager userManager,
        TenantManager tenantManager,
        IStringLocalizer<Resources.ValidationErrorMessageResource> validationlocalizer,
        IStringLocalizer<Resources.Resource> localizer,
        ILogger<UserTenantsController> logger) : BaseController<UserTenantsController>(logger)
    {
        private readonly TenantManager _tenantManager = tenantManager;
        private readonly UserManager _userManager = userManager;
        private readonly IStringLocalizer<Resources.ValidationErrorMessageResource> _validationlocalizer = validationlocalizer;

        // GET: UserTenant/Edit/5
        [Permission(PAPPermissions.Users.AssignTenants)]
        public async Task<IActionResult> Edit(string id, [FromServices] IAuthorizationService _authService)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return UserNotFound();
            }

            var applicationUser = await _userManager.FindByIdAsync(id);
            if (applicationUser is null)
            {
                return UserNotFound();
            }

            var applicationUserTenant = await _tenantManager.GetByEmailAsync(applicationUser.Email);
            if (applicationUserTenant == null)
            {
                return UserNotFound();
            }

            var tenants = await _tenantManager.GetAllAsync();
            ManageUserTenantViewModel model = new()
            {
                UserId = applicationUser.Id,
                UserName = applicationUser.UserName,
                UserTenants = [.. tenants.Select(r =>
                new UserTenantsViewModel() { TenantName = r.Name, Selected = applicationUserTenant.Exists(ur => ur.Name == r.Name) })],
            };

            if (!await _authService.IsSystemAdminAsync(User))
            {
                var tenantsCurrentUser = User.GetTenantsWithAnyPermission(PAPPermissions.Users.AssignTenants).Select(t => _tenantManager.GetByIdAsync(t).Result?.Name).ToList();
                model.UserTenants = [.. model.UserTenants.Where(t => tenantsCurrentUser.Contains(t.TenantName))];
            }

            return View(model);
        }

        // POST: UserTenant/Edit/5
        [HttpPost]
        [Permission(PAPPermissions.Users.AssignTenants)]
        public async Task<IActionResult> Edit(string id,
            ManageUserTenantViewModel manageUserTenantViewModel,
            [FromServices] IConfiguration configuration,
            [FromServices] IAuthorizationService _authService,
            [FromServices] RoleAssignmentPolicy roleAssignmentPolicy,
            [FromServices] RoleManager roleManager,
            [FromServices] IUserRoleTenantManager userRoleTenantManager)
        {
            if (id != manageUserTenantViewModel.UserId)
            {
                return UserNotFound();
            }

            var applicationUser = await _userManager.FindByIdAsync(id);
            if (applicationUser == null)
            {
                return UserNotFound();
            }

            if (manageUserTenantViewModel.UserTenants.TrueForAll(t => !t.Selected))
            {
                this.AddNotification(_validationlocalizer["AtLeastOne"], NotificationType.Warning);
                manageUserTenantViewModel.UserName = applicationUser.UserName;
                return View(manageUserTenantViewModel);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (!await _authService.IsSystemAdminAsync(User))
                    {
                        var tenantsCurrentUser = User.GetTenantsWithAnyPermission(PAPPermissions.Users.AssignTenants).Select(t => _tenantManager.GetByIdAsync(t).Result?.Name).ToList();
                        manageUserTenantViewModel.UserTenants = [.. manageUserTenantViewModel.UserTenants.Where(t => tenantsCurrentUser.Contains(t.TenantName))];
                    }

                    var tenantsAddNames = manageUserTenantViewModel.UserTenants
                        .Where(t => t.Selected && !_tenantManager.HasTenantAsync(applicationUser.Id, t.TenantName).Result)
                        .Select(s => s.TenantName).ToList();
                    var tenantNamesRemove = manageUserTenantViewModel.UserTenants
                        .Where(t => !t.Selected && _tenantManager.HasTenantAsync(applicationUser.Id, t.TenantName).Result)
                        .Select(s => s.TenantName).ToList();

                    // adding a tenant assigns the standard role, removing it removes all roles there: check every role first
                    var stdRole = configuration["StdRole"] is { } stdRoleName ? await roleManager.FindByNameAsync(stdRoleName) : null;
                    foreach (var tenantName in tenantsAddNames)
                    {
                        var tenant = await _tenantManager.GetByNameAsync(tenantName);
                        if (tenant is null || stdRole is null || !await roleAssignmentPolicy.CanAssignAsync(User, applicationUser.Id, stdRole, tenant.Id))
                            return Forbid();
                    }
                    foreach (var tenantName in tenantNamesRemove)
                    {
                        var tenant = await _tenantManager.GetByNameAsync(tenantName);
                        if (tenant is null)
                            return Forbid();
                        foreach (var role in await userRoleTenantManager.GetRolesForUserInTenantAsync(applicationUser.Id, tenant.Id))
                        {
                            if (!await roleAssignmentPolicy.CanAssignAsync(User, applicationUser.Id, role, tenant.Id))
                                return Forbid();
                        }
                    }

                    if (tenantsAddNames.Count != 0)
                    {
                        await _tenantManager.AddToTenantsAsync(applicationUser.Id, tenantsAddNames, stdRole!.Name!);
                    }

                    if (tenantNamesRemove.Count != 0)
                    {
                        await _tenantManager.RemoveFromTenantsAsync(applicationUser.Id, tenantNamesRemove);
                    }

                    // the changed rights apply with the next request of the user (effective access cache)
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    throw new DbUpdateConcurrencyException(ex.Message, ex.InnerException);
                }
            }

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