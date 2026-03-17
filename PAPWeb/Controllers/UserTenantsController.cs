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
using PAP.Web.Shared.Tenant;
using PAP.Web.Shared.User;

namespace PAP.Web.Controllers
{
    public class UserTenantsController(
        UserManager userManager,
        TenantManager tenantManager,
        IStringLocalizer<Resources.ValidationErrorMessageResource> validationlocalizer,
        ILogger<UserTenantsController> logger) : BaseController<UserTenantsController>(logger)
    {
        private readonly TenantManager _tenantManager = tenantManager;
        private readonly UserManager _userManager = userManager;
        private readonly IStringLocalizer<Resources.ValidationErrorMessageResource> _validationlocalizer = validationlocalizer;

        // GET: UserTenant/Edit/5
        [Permission(PAPPermissions.UpdateTenants, PAPPermissions.UpdateAllTenants)]
        public async Task<IActionResult> Edit(string id, [FromServices] IAuthorizationService _authService)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var applicationUser = await _userManager.FindByIdAsync(id);
            if (applicationUser is null)
            {
                return NotFound();
            }

            var applicationUserTenant = await _tenantManager.GetByEmailAsync(applicationUser.Email);
            if (applicationUserTenant == null)
            {
                return NotFound();
            }

            var tenants = await _tenantManager.GetAllAsync();
            ManageUserTenantViewModel model = new()
            {
                UserId = applicationUser.Id,
                UserName = applicationUser.UserName,
                UserTenants = [.. tenants.Select(r =>
                new UserTenantsViewModel() { TenantName = r.Name, Selected = applicationUserTenant.Exists(ur => ur.Name == r.Name) })],
            };

            if (!await _authService.AuthorizePermissionAsync(User, PAPPermissions.UpdateAllTenants))
            {
                var tenantsCurrentUser = User.GetTenantsWithAnyPermission(PAPPermissions.UpdateTenants).Select(t => _tenantManager.GetByIdAsync(t).Result?.Name).ToList();
                model.UserTenants = [.. model.UserTenants.Where(t => tenantsCurrentUser.Contains(t.TenantName))];
            }

            return View(model);
        }

        // POST: UserTenant/Edit/5
        [HttpPost]
        [Permission(PAPPermissions.UpdateTenants, PAPPermissions.UpdateAllTenants)]
        public async Task<IActionResult> Edit(string id,
            ManageUserTenantViewModel manageUserTenantViewModel,
            [FromServices] IConfiguration configuration,
            [FromServices] IAuthorizationService _authService)
        {
            if (id != manageUserTenantViewModel.UserId)
            {
                return NotFound();
            }

            var applicationUser = await _userManager.FindByIdAsync(id);
            if (applicationUser == null)
            {
                return NotFound();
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
                    if (!await _authService.AuthorizePermissionAsync(User, PAPPermissions.UpdateAllTenants))
                    {
                        var tenantsCurrentUser = User.GetTenantsWithAnyPermission(PAPPermissions.UpdateTenants).Select(t => _tenantManager.GetByIdAsync(t).Result?.Name).ToList();
                        manageUserTenantViewModel.UserTenants = [.. manageUserTenantViewModel.UserTenants.Where(t => tenantsCurrentUser.Contains(t.TenantName))];
                    }

                    var tenantsAdd = manageUserTenantViewModel.UserTenants.Where(r => r.Selected);
                    if (tenantsAdd.Any() && configuration["StdRole"] is not null)
                    {
                        var tenantsAddNames = tenantsAdd.Where(t => !_tenantManager.HasTenantAsync(applicationUser.Id, t.TenantName).Result).Select(s => s.TenantName).ToList();
                        await _tenantManager.AddToTenantsAsync(applicationUser.Id, tenantsAddNames, configuration["StdRole"]!);
                    }

                    var tenantsRemove = manageUserTenantViewModel.UserTenants.Where(r => !r.Selected).ToList();
                    if (tenantsRemove.Count != 0)
                    {
                        var tenantNamesRemove = tenantsRemove.Where(t => _tenantManager.HasTenantAsync(applicationUser.Id, t.TenantName).Result).Select(s => s.TenantName).ToList();
                        await _tenantManager.RemoveFromTenantsAsync(applicationUser.Id, tenantNamesRemove);
                    }
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    throw new DbUpdateConcurrencyException(ex.Message, ex.InnerException);
                }
            }

            return RedirectToAction("Index", "Users");
        }
    }
}