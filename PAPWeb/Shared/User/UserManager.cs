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
using PAP.Domain.Models.Identity;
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
            ThrowIfDisposed();

            return await userRoleTenantManager.GetRolesAsync(user);
        }

        public async Task<IList<string>> GetRolesAsync(ApplicationUser user, string tenantId)
        {
            ThrowIfDisposed();

            return await userRoleTenantManager.GetRolesAsync(user, tenantId);
        }

        public async Task<IList<string>> GetRolesAsync(string userId)
        {
            ThrowIfDisposed();
            var user = await Users
                .Where(u => u.Id == userId)
                .FirstOrDefaultAsync();

            return user is null
                ? throw new InvalidOperationException(string.Format($"UserId {userId} not found"))
                : await GetRolesAsync(user);
        }

        public async Task<IList<string>> GetRolesByEmailAsync(string email)
        {
            ThrowIfDisposed();
            var user = await Users
                .Where(u => u.Email.Equals(email))
                .FirstOrDefaultAsync();

            return user is null
                ? throw new InvalidOperationException(string.Format($"User with email {email} not found"))
                : await GetRolesAsync(user);
        }

        public override async Task<bool> IsInRoleAsync(ApplicationUser user, string role)
        {
            ThrowIfDisposed();

            var roles = await userRoleTenantManager.GetRolesAsync(user);
            return roles.Contains(role);
        }

        public async Task<bool> IsInRoleAsync(ApplicationUser user, string role, string tenantId)
        {
            ThrowIfDisposed();

            var roles = await userRoleTenantManager.GetRolesAsync(user, tenantId);
            return roles.Contains(role);
        }

        public async Task<bool> IsApprovedAsync(string userId)
        {
            ThrowIfDisposed();
            if (Store is not UserStore) throw new InvalidCastException("Store is not of type UserStore");

            var user = await FindByIdAsync(userId);
            return user is null ? throw new InvalidOperationException($"UserId {userId} not found") : user is { IsApproved: true };
        }

        public async Task<ApplicationUser?> FindByADUsernameAsync(string adusername)
        {
            ThrowIfDisposed();
            if (Store is not UserStore store) throw new InvalidCastException("Store is not of type UserStore");
            ArgumentNullException.ThrowIfNull(adusername);

            var user = await store.FindByADNameAsync(adusername);
            return user;
        }

        public async Task<List<ApplicationUser>> GetUsersInRoleAsync(params string[] roles)
        {
            ThrowIfDisposed();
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
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(user);
            ArgumentNullException.ThrowIfNull(roleName);
            ArgumentNullException.ThrowIfNull(tenantId);

            return await userRoleTenantManager.RemoveRoleFromUserInTenantAsync(user.Id, roleName, tenantId)
                .ConfigureAwait(false);
        }

        public async Task<IdentityResult> RemoveFromRoleAsync(string userId, string roleName)
        {
            ThrowIfDisposed();
            if (Store is not UserStore) throw new InvalidCastException("Store is not of type UserStore");

            var user = await FindByIdAsync(userId) ?? throw new InvalidOperationException($"UserId {userId} not found");
            return await RemoveFromRoleAsync(user, roleName);
        }

        public async Task<IdentityResult> SetIsApprovedAsync(string userId)
        {
            ThrowIfDisposed();
            if (Store is not UserStore store) throw new InvalidCastException("Store is not of type UserStore");

            return await store.SetIsApprovedAsync(userId);
        }

        public async Task SetLastActivityDateAsync(string userName, DateTimeOffset date)
        {
            ThrowIfDisposed();
            if (Store is not UserStore store) throw new InvalidCastException("Store is not of type UserStore");

            var user = await FindByNameAsync(userName) ?? throw new InvalidOperationException($"UserId {userName} not found");
            await store.SetLastActiveAsync(user, date);
        }

        public void SetLastActivityDate(string userName, DateTimeOffset date)
        {
            ThrowIfDisposed();
            Task.Run(() => SetLastActivityDateAsync(userName, date)).Wait();
        }

        public async Task SetLanguageAsync(string userName, string language)
        {
            ThrowIfDisposed();
            if (Store is not UserStore store) throw new InvalidCastException("Store is not of type UserStore");

            var user = await FindByNameAsync(userName) ?? throw new InvalidOperationException($"UserId {userName} not found");
            await store.SetLanguageAsync(user, language);
        }

        public void SetLanguage(string userName, string language)
        {
            ThrowIfDisposed();
            Task.Run(() => SetLanguageAsync(userName, language)).Wait();
        }

        // TODO: check if we need this in all scenarios and if it is already handled internal
        public async Task SetLastLoginDateAsync(string userName, DateTimeOffset date)
        {
            ThrowIfDisposed();
            if (Store is not UserStore store) throw new InvalidCastException("Store is not of type UserStore");

            var user = await FindByNameAsync(userName) ?? throw new InvalidOperationException($"UserId {userName} not found");
            await store.SetLastLoginDateAsync(user, date);
        }

        public void SetLastLoginDate(string userName, DateTimeOffset date)
        {
            ThrowIfDisposed();
            Task.Run(() => SetLastLoginDateAsync(userName, date)).Wait();
        }

        public async Task<IdentityResult> ApproveAsync(string userId)
        {
            ThrowIfDisposed();
            var user = await FindByIdAsync(userId) ?? throw new InvalidOperationException($"UserId {userId} not found");
            user.IsApproved = true;
            return await UpdateAsync(user);
        }

        public async Task<bool> VerifyPasswordAnswerAsync(string userId, string answer)
        {
            ThrowIfDisposed();
            var user = await FindByIdAsync(userId) ?? throw new InvalidOperationException($"UserId {userId} not found");
            var hashedAnswer = PasswordHasher.HashPassword(user, answer);

            var result = PasswordHasher.VerifyHashedPassword(user, user.PasswordAnswer ?? "", hashedAnswer);

            return await Task.FromResult(result == PasswordVerificationResult.Success);
        }

        public async Task<string> GetPrefferredLanguageAsync(string userName)
        {
            ThrowIfDisposed();
            if (Store is not UserStore store) throw new InvalidCastException("Store is not of type UserStore");

            var user = await FindByNameAsync(userName) ?? new ApplicationUser(); // langugae will be null if user not found

            return await store.GetPrefferredLanguageAsync(user);
        }

        public async Task<IList<ApplicationUser>> GetNotApprovedAsync()
        {
            ThrowIfDisposed();
            return await Users.Where(u => !u.IsApproved).ToListAsync();
        }

        public async Task<IList<ApplicationUser>> GetUsersForTenantAsync(string tenantName)
        {
            ThrowIfDisposed();
            return tenantName is null
                ? throw new ArgumentNullException(nameof(tenantName))
                : (IList<ApplicationUser>)await Users.Where(u => u.UserRoleTenants.Any(t => t.Tenant.Name.Equals(tenantName))).ToListAsync();
        }

        public async Task<string?> GetUserIdByUsernameAsync(string username)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNullOrWhiteSpace(username);

            var user = await Store.FindByNameAsync(NormalizeName(username), CancellationToken).ConfigureAwait(false);

            return user?.Id;
        }

        public async Task<IList<ApplicationUser>> GetUsersForTenantIdAsync(string tenantId)
        {
            ThrowIfDisposed();
            return tenantId is null
                ? throw new ArgumentNullException(nameof(tenantId))
                : (IList<ApplicationUser>)await Users.Where(u => u.UserRoleTenants.Any(t => t.TenantId.Equals(tenantId))).ToListAsync();
        }

        public bool GetAuthenticatorAppEnabled(ApplicationUser user)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(user);

            return user.TwoFactorMethod is not null && user.TwoFactorMethod == TwoFactorMethod.AUTHENTICATORAPP;
        }

        public virtual async Task<IdentityResult> SetAuthenticatorAppEnabledAsync(ApplicationUser user, bool enabled)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(user);

            user.TwoFactorMethod = enabled ? TwoFactorMethod.AUTHENTICATORAPP : TwoFactorMethod.EMAIL;
            return await UpdateUserAsync(user).ConfigureAwait(false);
        }

        public async Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string roleName, string tenantId)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(user);
            ArgumentNullException.ThrowIfNull(roleName);
            ArgumentNullException.ThrowIfNull(tenantId);

            return await userRoleTenantManager.AssignRoleToUserInTenantAsync(user.Id, roleName, tenantId)
                .ConfigureAwait(false);
        }

        public async Task<IdentityResult> AddToRoleAsync(string userId, string roleName, string tenantId)
        {
            ThrowIfDisposed();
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