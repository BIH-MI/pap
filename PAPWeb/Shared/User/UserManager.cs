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

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Shared.Tenant;
using System.Data;

namespace PAP.Web.Shared.User
{
    public class UserManager(IUserStore<ApplicationUser> userStore,
        IOptions<IdentityOptions> optionsAccessor,
        IPasswordHasher<ApplicationUser> passwordHasher,
        IEnumerable<IUserValidator<ApplicationUser>> userValidators,
        IEnumerable<IPasswordValidator<ApplicationUser>> passwordValidators,
        ILookupNormalizer keyNormalizer, IdentityErrorDescriber errors,
        IServiceProvider services,
        ILogger<UserManager<ApplicationUser>> logger,
        IUserRoleTenantManager userRoleTenantManager) : UserManager<ApplicationUser>(userStore, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
    {
        public override async Task<IList<string>> GetRolesAsync(ApplicationUser user)
        {
            return await userRoleTenantManager.GetRolesAsync(user);
        }

        public async Task<IList<string>> GetRolesAsync(ApplicationUser user, string tenantId)
        {
            return await userRoleTenantManager.GetRolesAsync(user, tenantId);
        }

        public async Task<IList<string>> GetRolesAsync(string userId)
        {
            var user = await Users
                .Where(u => u.Id == userId)
                .FirstOrDefaultAsync();

            return user is null
                ? throw new InvalidOperationException(string.Format($"UserId {userId} not found"))
                : await GetRolesAsync(user);
        }

        public async Task<IList<string>> GetRolesByEmailAsync(string email)
        {
            var user = await Users
                .Where(u => u.Email.Equals(email))
                .FirstOrDefaultAsync();

            return user is null
                ? throw new InvalidOperationException(string.Format($"User with email {email} not found"))
                : await GetRolesAsync(user);
        }

        public override async Task<bool> IsInRoleAsync(ApplicationUser user, string role)
        {
            var roles = await userRoleTenantManager.GetRolesAsync(user);
            return roles.Contains(role);
        }

        public async Task<bool> IsInRoleAsync(ApplicationUser user, string role, string tenantId)
        {
            var roles = await userRoleTenantManager.GetRolesAsync(user, tenantId);
            return roles.Contains(role);
        }

        public async Task<bool> IsApprovedAsync(string userId)
        {
            if (Store is not UserStore) throw new InvalidCastException("Store is not of type UserStore");

            var user = await FindByIdAsync(userId);
            return user is null ? throw new InvalidOperationException($"UserId {userId} not found") : user is { IsApproved: true };
        }

        public async Task<ApplicationUser?> FindByADUsernameAsync(string adusername)
        {
            if (Store is not UserStore store) throw new InvalidCastException("Store is not of type UserStore");
            ArgumentNullException.ThrowIfNull(adusername);

            var user = await store.FindByADNameAsync(adusername);
            return user;
        }

        public async Task<List<ApplicationUser>> GetUsersInRoleAsync(params string[] roles)
        {
            if (Store is not UserStore store) throw new InvalidCastException("Store is not of type UserStore");

            List<ApplicationUser> users = [];
            foreach (var role in roles)
            {
                users.AddRange(await store.GetUsersInRoleAsync(NormalizeName(role)));
            }

            return users;
        }

        // TODO : Implement this method to update the user in the store
        public override async Task<IdentityResult> RemoveFromRolesAsync(ApplicationUser user, IEnumerable<string> roles)
        {
            return await base.RemoveFromRolesAsync(user, roles);
        }

        public async Task<IdentityResult> RemoveFromRoleAsync(ApplicationUser user, string roleName, string tenantId)
        {
            ArgumentNullException.ThrowIfNull(user);
            ArgumentNullException.ThrowIfNull(roleName);
            ArgumentNullException.ThrowIfNull(tenantId);

            return await userRoleTenantManager.RemoveRoleFromUserInTenantAsync(user.Id, roleName, tenantId)
                .ConfigureAwait(false);
        }

        public async Task<IdentityResult> RemoveFromRoleAsync(string userId, string roleName)
        {
            if (Store is not UserStore) throw new InvalidCastException("Store is not of type UserStore");

            var user = await FindByIdAsync(userId) ?? throw new InvalidOperationException($"UserId {userId} not found");
            return await RemoveFromRoleAsync(user, roleName);
        }

        public async Task<IdentityResult> SetIsApprovedAsync(string userId)
        {
            if (Store is not UserStore store) throw new InvalidCastException("Store is not of type UserStore");

            return await store.SetIsApprovedAsync(userId);
        }

        public async Task SetLastActivityDateAsync(string userName, DateTimeOffset date)
        {
            if (Store is not UserStore store) throw new InvalidCastException("Store is not of type UserStore");

            var user = await FindByNameAsync(userName) ?? throw new InvalidOperationException($"UserId {userName} not found");
            await store.SetLastActiveAsync(user, date);
        }

        public void SetLastActivityDate(string userName, DateTimeOffset date)
        {
            Task.Run(() => SetLastActivityDateAsync(userName, date)).Wait();
        }

        public async Task SetLanguageAsync(string userName, string language)
        {
            if (Store is not UserStore store) throw new InvalidCastException("Store is not of type UserStore");

            var user = await FindByNameAsync(userName) ?? throw new InvalidOperationException($"UserId {userName} not found");
            await store.SetLanguageAsync(user, language);
        }

        public void SetLanguage(string userName, string language)
        {
            Task.Run(() => SetLanguageAsync(userName, language)).Wait();
        }

        // TODO: check if we need this in all scenarios and if it is already handled internal
        public async Task SetLastLoginDateAsync(string userName, DateTimeOffset date)
        {
            if (Store is not UserStore store) throw new InvalidCastException("Store is not of type UserStore");

            var user = await FindByNameAsync(userName) ?? throw new InvalidOperationException($"UserId {userName} not found");
            await store.SetLastLoginDateAsync(user, date);
        }

        public void SetLastLoginDate(string userName, DateTimeOffset date)
        {
            Task.Run(() => SetLastLoginDateAsync(userName, date)).Wait();
        }

        public async Task<IdentityResult> ApproveAsync(string userId)
        {
            var user = await FindByIdAsync(userId) ?? throw new InvalidOperationException($"UserId {userId} not found");
            return await ApproveAsync(user);
        }

        /// <summary>Approves an already loaded user (also a pending registration outside the tenant filter).</summary>
        public async Task<IdentityResult> ApproveAsync(ApplicationUser user)
        {
            user.IsApproved = true;
            return await UpdateAsync(user);
        }

        public async Task<bool> VerifyPasswordAnswerAsync(string userId, string answer)
        {
            var user = await FindByIdAsync(userId) ?? throw new InvalidOperationException($"UserId {userId} not found");
            var hashedAnswer = PasswordHasher.HashPassword(user, answer);

            var result = PasswordHasher.VerifyHashedPassword(user, user.PasswordAnswer ?? "", hashedAnswer);

            return await Task.FromResult(result == PasswordVerificationResult.Success);
        }

        public async Task<string> GetPrefferredLanguageAsync(string userName)
        {
            if (Store is not UserStore store) throw new InvalidCastException("Store is not of type UserStore");

            var user = await FindByNameAsync(userName) ?? new ApplicationUser(); // langugae will be null if user not found

            return await store.GetPrefferredLanguageAsync(user);
        }

        public async Task<IList<ApplicationUser>> GetNotApprovedAsync()
        {
            var inTenants = await Users.Where(u => !u.IsApproved &&
            (
                !u.LockoutEnd.HasValue ||
                u.LockoutEnd <= DateTimeOffset.UtcNow
            )).ToListAsync();

            return [.. inTenants.UnionBy(await GetPendingRegistrationsAsync(), u => u.Id)];
        }

        /// <summary>
        /// External self registrations waiting for approval. They have no tenant yet and are therefore outside
        /// every tenant filter; callers must ensure the current user may approve users.
        /// </summary>
        public async Task<List<ApplicationUser>> GetPendingRegistrationsAsync()
        {
            return await Users.IgnoreQueryFilters()
                .Where(u => !u.IsApproved && !u.UserRoleTenants.Any()
                    && (!u.LockoutEnd.HasValue || u.LockoutEnd <= DateTimeOffset.UtcNow))
                .ToListAsync();
        }

        /// <summary>A single pending registration (see <see cref="GetPendingRegistrationsAsync"/>).</summary>
        public async Task<ApplicationUser?> FindPendingRegistrationAsync(string userId)
        {
            return await Users.IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Id == userId && !u.IsApproved && !u.UserRoleTenants.Any());
        }

        public async Task<IList<ApplicationUser>> GetUsersForTenantAsync(string tenantName)
        {
            return tenantName is null
                ? throw new ArgumentNullException(nameof(tenantName))
                : (IList<ApplicationUser>)await Users.Where(u => u.UserRoleTenants.Any(t => t.Tenant.Name.Equals(tenantName))).ToListAsync();
        }

        public async Task<ApplicationUser?> GetUserAsync(
            string id,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(id);

            return await Store.FindByIdAsync(id,cancellationToken);
        }

        public async Task<ServicePrincipal?> GetServicePrincipalAsync(
            string principalId,
            CancellationToken cancellationToken = default)
        {
            if (Store is not UserStore store) throw new InvalidCastException("Store is not of type UserStore");

            return await store.FindServicePrinipalAsync(principalId, cancellationToken);
        }

        public async Task<string?> GetUserIdByUsernameAsync(string username)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(username);

            var user = await Store.FindByNameAsync(NormalizeName(username), CancellationToken).ConfigureAwait(false);

            return user?.Id;
        }

        public async Task<IList<ApplicationUser>> GetUsersForTenantIdAsync(string tenantId)
        {
            return tenantId is null
                ? throw new ArgumentNullException(nameof(tenantId))
                : (IList<ApplicationUser>)await Users.Where(u => u.UserRoleTenants.Any(t => t.TenantId.Equals(tenantId))).ToListAsync();
        }

        public bool GetAuthenticatorAppEnabled(ApplicationUser user)
        {
            ArgumentNullException.ThrowIfNull(user);

            return user.TwoFactorMethod is not null && user.TwoFactorMethod == TwoFactorMethod.AUTHENTICATORAPP;
        }

        public virtual async Task<IdentityResult> SetAuthenticatorAppEnabledAsync(ApplicationUser user, bool enabled)
        {
            ArgumentNullException.ThrowIfNull(user);

            user.TwoFactorMethod = enabled ? TwoFactorMethod.AUTHENTICATORAPP : TwoFactorMethod.EMAIL;
            return await UpdateUserAsync(user).ConfigureAwait(false);
        }

        public async Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string roleName, string tenantId)
        {
            ArgumentNullException.ThrowIfNull(user);
            ArgumentNullException.ThrowIfNull(roleName);
            ArgumentNullException.ThrowIfNull(tenantId);

            return await userRoleTenantManager.AssignRoleToUserInTenantAsync(user.Id, roleName, tenantId)
                .ConfigureAwait(false);
        }

        public async Task<IdentityResult> AddToRoleAsync(string userId, string roleName, string tenantId)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(userId);
            ArgumentNullException.ThrowIfNullOrWhiteSpace(roleName);
            ArgumentNullException.ThrowIfNull(tenantId);

            var user = await Store.FindByIdAsync(userId, CancellationToken) ?? throw new InvalidOperationException($"UserId {userId} not found"); // Pass CancellationToken.None to resolve CS7036
            try
            {
                return await AddToRoleAsync(user, roleName, tenantId);
            }
            catch (Exception e)
            {
                return IdentityResult.Failed(new IdentityError() { Description = e.Message });
            }
        }
    }
}