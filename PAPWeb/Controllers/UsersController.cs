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
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.User;
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Models.ViewModels.User;
using PAP.Web.Services.EmailService;
using PAP.Web.Shared.Authentication;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Claims;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Person;
using PAP.Web.Shared.Role;
using PAP.Web.Shared.Tenant;
using PAP.Web.Shared.User;

namespace PAP.Web.Controllers
{
    public class UsersController(
        UserManager userManager,
        TenantManager tenantManager,
        PersonManager personManager,
        RoleManager<ApplicationRole> roleManager,
        IMapper mapper,
        IStringLocalizer<Resource> localizer,
        IAuthorizationService authService,
        ILogger<UsersController> logger) : BaseController<UsersController>(logger)
    {
        // GET: Users
        [Permission(PAPPermissions.Users.View)]
        public async Task<IActionResult> Index([FromServices] RoleAssignmentPolicy roleAssignmentPolicy, string? filter = null)
        {
            // 1. Apply basic filter
            IQueryable<ApplicationUser> query = userManager.Users;
            var newUsersOnly = !string.IsNullOrEmpty(filter) && filter == "new";
            if (newUsersOnly)
            {
                ViewData[nameof(filter)] = "new";
                query = query.Where(u => !u.IsApproved);
            }

            var users = await query.ToListAsync();

            // pending registrations have no tenant yet; approvers see them
            var pending = newUsersOnly && await authService.AuthorizePermissionAsync(User!, PAPPermissions.Users.Approve)
                ? await userManager.GetPendingRegistrationsAsync()
                : [];

            // 2. System administrators see all users, everybody else the users of the own tenants
            if (!await authService.IsSystemAdminAsync(User!))
            {
                // Only load users from tenants to which the user has access
                var tenants = User.GetTenantsWithAnyPermission(PAPPermissions.Users.View);
                var tenantNames = tenants.Select(t => tenantManager.GetByIdAsync(t).Result!.Name);

                // New set only from tenants to which the user has access
                var tenantUsers = new List<ApplicationUser>();
                foreach (var tenant in tenantNames)
                {
                    tenantUsers.AddRange(await userManager.GetUsersForTenantAsync(tenant));
                }

                users = [.. users.Intersect(tenantUsers)];

                // system administrators are only listed for system administrators
                users = [.. users.Where(u => !u.IsSystemAdmin)];

                // holders of administrator roles are only listed for tenant administrators
                var isTenantAdministrator = false;
                foreach (var tenant in tenants)
                    isTenantAdministrator |= await roleAssignmentPolicy.IsTenantAdministratorAsync(User!, tenant);
                if (!isTenantAdministrator)
                {
                    var rolesToRemove = await roleManager.Roles
                        .Where(r => r.AssignmentLevel != RoleAssignmentLevel.Process)
                        .Select(r => r.Name)
                        .ToListAsync();

                    if (rolesToRemove.Count > 0)
                    {
                        var usersRemove = await userManager.GetUsersInRoleAsync([.. rolesToRemove!]);
                        users = [.. users.Except(usersRemove)];
                    }
                }

                // No permanently blocked users
                users = [.. users.Where(u => !u.IsLockedOutPermanent)];
            }

            users = [.. users.UnionBy(pending, u => u.Id)];

            // 3. Mapping into the ViewModel
            var model = mapper.Map<IEnumerable<ApplicationUser>, IEnumerable<UserViewModel>>(users);
            return model != null ? View(model) : Problem("Entity set 'IdentityContext.Users' is null.");
        }

        // GET: Users/Details/5
        [Permission(PAPPermissions.Users.View)]
        public async Task<IActionResult> Details(string id, [FromServices] RoleAssignmentPolicy roleAssignmentPolicy)
        {
            if (id is null || userManager.Users is null)
            {
                return UserNotFound();
            }

            var applicationUser = await FindUserForAdministrationAsync(id);
            if (applicationUser is null)
            {
                return UserNotFound();
            }

            var model = mapper.Map<ApplicationUser, UserDetailsViewModel>(applicationUser);

            // the approval dialog offers only the tenants of the approver and the roles he may assign there;
            // the POST checks every change again
            var availableTenants = await tenantManager.GetAllAsync();
            if (!await authService.IsSystemAdminAsync(User))
            {
                var approverTenants = User.GetTenantsWithAnyPermission(PAPPermissions.Users.Approve);
                availableTenants = [.. availableTenants.Where(t => approverTenants.Contains(t.Id, StringComparer.OrdinalIgnoreCase))];
            }

            var roles = await roleManager.Roles.ToListAsync();

            model.Tenants = [];
            foreach (var tenant in availableTenants)
            {
                var assignableRoles = new List<SelectListItem>();
                foreach (var role in roles)
                {
                    if (await roleAssignmentPolicy.CanAssignAsync(User, applicationUser.Id, role, tenant.Id))
                        assignableRoles.Add(new SelectListItem { Text = role.Name, Value = role.Id });
                }

                model.Tenants.Add(new TenantRolesViewModel()
                {
                    TenantId = tenant.Id,
                    TenantName = tenant.Name,
                    IsSelected = applicationUser.UserRoleTenants.Any(urt => urt.TenantId == tenant.Id),
                    AvailableRoles = assignableRoles,
                    SelectedRoleIds = [.. (await userManager.GetRolesAsync(applicationUser, tenant.Id)).Select(r => roles.Single(x => x.Name == r).Id)]
                });
            }

            return View(mapper.Map<Person, UserDetailsViewModel>((await personManager.GetByUserAsync(applicationUser))!, model));
        }

        // POST: Users/Approve/5
        [HttpPost]
        [Permission(PAPPermissions.Users.Approve)]
        public async Task<IActionResult> Approve(
            string id,
            ApproveModel model,
            [FromServices] IEmailService emailService,
            [FromServices] IUserRoleTenantManager userRoleTenantManager,
            [FromServices] RoleAssignmentPolicy roleAssignmentPolicy,
            [FromServices] PAP.Domain.DAL.IdentityContext identityContext)
        {
            if (id is null || userManager.Users is null)
            {
                return UserNotFound();
            }

            var (applicationUser, isPendingRegistration) = await FindUserOrPendingRegistrationAsync(id);
            if (applicationUser == null)
            {
                return UserNotFound();
            }

            // the approver acts only in the tenants in which he may approve users; posted tenants outside are ignored
            var approverTenants = User.GetTenantsWithAnyPermission(PAPPermissions.Users.Approve);
            model.Tenants = [.. model.Tenants.Where(t => t is not null && approverTenants.Contains(t.TenantId, StringComparer.OrdinalIgnoreCase))];

            if (model.Tenants.Count == 0)
            {
                this.AddNotification(localizer["MessageUserHasToHaveMinOneTenant"], NotificationType.Warning);
                return RedirectToAction(nameof(Details), new { id });
            }

            // every role that is added or removed (also by removing a tenant) must be assignable by the approver
            foreach (var tenant in model.Tenants)
            {
                var existingRoles = await userRoleTenantManager.GetRolesForUserInTenantAsync(applicationUser.Id, tenant.TenantId);
                var selectedRoleIds = tenant.IsSelected ? tenant.SelectedRoleIds ?? [] : [];

                var changedRoles = existingRoles.Where(r => !selectedRoleIds.Contains(r.Id)).ToList();
                foreach (var roleId in selectedRoleIds.Except(existingRoles.Select(r => r.Id)))
                {
                    var role = await roleManager.FindByIdAsync(roleId);
                    if (role is null)
                        return BadRequest();
                    changedRoles.Add(role);
                }

                foreach (var role in changedRoles)
                {
                    if (!await roleAssignmentPolicy.CanAssignAsync(User, applicationUser.Id, role, tenant.TenantId))
                        return Forbid();
                }
            }

            // a pending registration has no tenant yet and is invisible for the managers below until it gets its
            // first role; all permission checks for this user and these tenants have been made above
            using var pendingLookup = isPendingRegistration ? identityContext.BeginTenantFreeLookup() : null;

            if (!applicationUser.IsApproved)
            {
                // approve user
                await userManager.ApproveAsync(applicationUser);

                // send confirmation email
                await emailService.AccountApprovedAsync(applicationUser.Email);
                // add roles and remove tenants

                this.AddNotification(localizer["MessageUserApproved"], NotificationType.Success);
            }

            if (ModelState.IsValid)
            {
                if (model.Tenants.Any(t => t.IsSelected && t.SelectedRoleIds.Count < 1))
                {
                    this.AddNotification(localizer["MessageUserHasToHaveMinOneRole"], NotificationType.Warning);
                    return RedirectToAction(nameof(Details), new { id });
                }

                // remove unselected tenants
                var unselectedTenants = model.Tenants.Where(t => !t.IsSelected).Select(t => tenantManager.GetByIdAsync(t.TenantId).Result!.Name).ToList();
                await tenantManager.RemoveFromTenantsAsync(applicationUser.Id, unselectedTenants);

                // selected tenants handle roles
                foreach (var item in model.Tenants.Where(t => t.IsSelected))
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

                this.AddNotification(localizer["MessageRolesAssigned"], NotificationType.Success);

                // the changed rights apply with the next request of the user (effective access cache)
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Users/Edit/5
        [Permission(PAPPermissions.Users.Edit)]
        public async Task<IActionResult> Edit(string id)
        {
            if (id is null || userManager.Users is null)
            {
                return UserNotFound();
            }

            var applicationUser = await userManager.FindByIdAsync(id);
            if (applicationUser == null)
            {
                return UserNotFound();
            }

            // system administrators are only maintained by system administrators
            if (applicationUser.IsSystemAdmin && !await authService.IsSystemAdminAsync(User))
            {
                return Forbid();
            }

            var model = mapper.Map<ApplicationUser, EditUserViewModel>(applicationUser);

            return View(mapper.Map<Person, EditUserViewModel>((await personManager.GetByUserAsync(applicationUser))!, model));
        }

        // POST: Users/Edit/5
        [HttpPost]
        [Permission(PAPPermissions.Users.Edit)]
        public async Task<IActionResult> Edit(string id, EditUserViewModel EditUserViewModel)
        {
            if (id != EditUserViewModel.Id)
            {
                return UserNotFound();
            }

            var applicationUser = await userManager.FindByIdAsync(id);
            if (applicationUser == null)
            {
                return UserNotFound();
            }

            if (applicationUser.IsSystemAdmin && !await authService.IsSystemAdminAsync(User))
            {
                return Forbid();
            }

            var person = await personManager.GetByUserAsync(applicationUser);
            if (person == null)
            {
                return UserNotFound();
            }

            if (ModelState.IsValid)
            {
                applicationUser = mapper.Map(EditUserViewModel, applicationUser);
                person = mapper.Map(EditUserViewModel, person);
                try
                {
                    await userManager.UpdateAsync(applicationUser);
                    await personManager.UpdateAsync(person);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ApplicationUserExists(applicationUser.Id))
                    {
                        return UserNotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            return View(EditUserViewModel);
        }

        /// <summary>User of the own tenants, or a pending registration without tenant for approvers.</summary>
        private async Task<ApplicationUser?> FindUserForAdministrationAsync(string id) =>
            (await FindUserOrPendingRegistrationAsync(id)).User;

        private async Task<(ApplicationUser? User, bool IsPendingRegistration)> FindUserOrPendingRegistrationAsync(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user is not null)
                return (user, false);

            if (!await authService.AuthorizePermissionAsync(User, PAPPermissions.Users.Approve))
                return (null, false);

            var pending = await userManager.FindPendingRegistrationAsync(id);
            return (pending, pending is not null);
        }

        // a user outside the own tenants is reported like a missing one, as a notification instead of a 404 page
        private RedirectToActionResult UserNotFound()
        {
            this.AddNotification(localizer["MessageUserNotFound"], NotificationType.Warning);
            return RedirectToAction(nameof(Index));
        }

        private bool ApplicationUserExists(string id)
        {
            return userManager.FindByIdAsync(id) != null;
        }
    }
}