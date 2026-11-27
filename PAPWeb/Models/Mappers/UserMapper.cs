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

using PAP.Domain.Models.Identity;
using PAP.Web.Models.ViewModels.Tenant;
using PAP.Web.Models.ViewModels.User;
using PAP.Web.Shared.Claims;
using Riok.Mapperly.Abstractions;

namespace PAP.Web.Models.Mappers
{
    /// <summary>Users, roles and tenants of the identity store.</summary>
    [Mapper]
    public static partial class UserMapper
    {
        // the person data (name, title) comes from the Person, see PersonMapper
        [MapperIgnoreTarget(nameof(EditUserViewModel.FirstName))]
        [MapperIgnoreTarget(nameof(EditUserViewModel.LastName))]
        [MapperIgnoreTarget(nameof(EditUserViewModel.AcademicTitle))]
        [MapProperty(nameof(ApplicationUser.IsLockedOutPermanent), nameof(EditUserViewModel.LockoutPermanent))]
        public static partial EditUserViewModel ToEditUser(ApplicationUser user);

        /// <summary>Applies the edit form to the stored user. Administrative and security fields are never taken from the form.</summary>
        public static void UpdateUser(EditUserViewModel model, ApplicationUser user)
        {
            ApplyEditUser(model, user);
            // IsLockedOutPermanent sets LockoutEnd (MaxValue or null) and is therefore applied last, as before
            user.IsLockedOutPermanent = model.LockoutPermanent;
        }

        [MapperIgnoreTarget(nameof(ApplicationUser.IsLockedOutPermanent))]
        [MapperIgnoreTarget(nameof(ApplicationUser.LockoutEnd))]
        [MapperIgnoreTarget(nameof(ApplicationUser.ADUserName))]
        [MapperIgnoreTarget(nameof(ApplicationUser.IsSystemAdmin))]
        [MapperIgnoreTarget(nameof(ApplicationUser.DateCreated))]
        [MapperIgnoreTarget(nameof(ApplicationUser.UpdatedAt))]
        [MapperIgnoreTarget(nameof(ApplicationUser.UpdatedBy))]
        [MapperIgnoreTarget(nameof(ApplicationUser.UpdatedById))]
        [MapperIgnoreTarget(nameof(ApplicationUser.LastActivityDate))]
        [MapperIgnoreTarget(nameof(ApplicationUser.LastLoginDate))]
        [MapperIgnoreTarget(nameof(ApplicationUser.LastPasswordChangedDate))]
        [MapperIgnoreTarget(nameof(ApplicationUser.PasswordQuestion))]
        [MapperIgnoreTarget(nameof(ApplicationUser.PasswordAnswer))]
        [MapperIgnoreTarget(nameof(ApplicationUser.UserRoleTenants))]
        [MapperIgnoreTarget(nameof(ApplicationUser.PreviousUserPasswords))]
        [MapperIgnoreTarget(nameof(ApplicationUser.UserName))]
        [MapperIgnoreTarget(nameof(ApplicationUser.Claims))]
        [MapperIgnoreTarget(nameof(ApplicationUser.Logins))]
        [MapperIgnoreTarget(nameof(ApplicationUser.Tokens))]
        [MapperIgnoreTarget(nameof(ApplicationUser.NormalizedUserName))]
        [MapperIgnoreTarget(nameof(ApplicationUser.NormalizedEmail))]
        [MapperIgnoreTarget(nameof(ApplicationUser.PasswordHash))]
        [MapperIgnoreTarget(nameof(ApplicationUser.SecurityStamp))]
        [MapperIgnoreTarget(nameof(ApplicationUser.ConcurrencyStamp))]
        [MapperIgnoreTarget(nameof(ApplicationUser.PhoneNumber))]
        [MapperIgnoreTarget(nameof(ApplicationUser.PhoneNumberConfirmed))]
        [MapperIgnoreTarget(nameof(ApplicationUser.TwoFactorMethod))]
        [MapperIgnoreSource(nameof(EditUserViewModel.LockoutPermanent))]
        [MapperIgnoreSource(nameof(EditUserViewModel.LockoutEnd))]
        private static partial void ApplyEditUser(EditUserViewModel model, [MappingTarget] ApplicationUser user);

        [MapperIgnoreTarget(nameof(UserDetailsViewModel.FirstName))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.LastName))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.AcademicTitle))]
        [MapperIgnoreTarget(nameof(UserDetailsViewModel.Tenants))]
        [MapProperty(nameof(ApplicationUser.IsLockedOutPermanent), nameof(UserDetailsViewModel.LockoutPermanent))]
        public static partial UserDetailsViewModel ToUserDetails(ApplicationUser user);

        public static IEnumerable<UserViewModel> ToUsers(IEnumerable<ApplicationUser> users) => users.Select(ToUser).ToList();

        [MapPropertyFromSource(nameof(UserViewModel.UserRoleTenants), Use = nameof(RolesByTenant))]
        public static partial UserViewModel ToUser(ApplicationUser user);

        [MapPropertyFromSource(nameof(RoleViewModel.RolePermissions), Use = nameof(Permissions))]
        [MapperIgnoreTarget(nameof(RoleViewModel.StandardRoleMatch))]
        public static partial RoleViewModel ToRole(ApplicationRole role);

        public static partial EditRoleViewModel ToEditRole(ApplicationRole role);

        [MapperIgnoreTarget(nameof(ApplicationRole.NormalizedName))]
        [MapperIgnoreTarget(nameof(ApplicationRole.ConcurrencyStamp))]
        [MapperIgnoreTarget(nameof(ApplicationRole.UserRoleTenants))]
        [MapperIgnoreTarget(nameof(ApplicationRole.RoleClaims))]
        [MapperIgnoreTarget(nameof(ApplicationRole.ServicePrincipalRoleTenants))]
        public static partial void UpdateRole(EditRoleViewModel model, [MappingTarget] ApplicationRole role);

        public static partial EditTenantViewModel ToEditTenant(ApplicationTenant tenant);

        /// <summary>Only the description is editable; the name identifies the tenant in the code.</summary>
        public static void UpdateTenant(EditTenantViewModel model, ApplicationTenant tenant)
            => tenant.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

        private static IDictionary<string, string[]> RolesByTenant(ApplicationUser user)
            => user.UserRoleTenants
                .GroupBy(r => r.Tenant.Name)
                .ToDictionary(g => g.Key, g => g.Select(r => r.Role.Name).Distinct().ToArray());

        private static IEnumerable<string> Permissions(ApplicationRole role)
            => role.RoleClaims
                .Where(c => c.ClaimType!.Equals(PAPClaimTypes.Permission))
                .OrderBy(o => o.ClaimValue)
                .Select(r => r.ClaimValue);
    }
}
