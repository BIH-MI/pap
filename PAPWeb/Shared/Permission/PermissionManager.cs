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
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Common;

namespace PAP.Web.Shared.Permission
{
    // poss. TODO: Caching permissions IMemoryCache
    public class PermissionManager(IServiceScopeFactory scopeFactory = null) : ManagerBase<IdentityContext, PermissionStore>(scopeFactory)
    {
        private readonly UpperInvariantLookupNormalizer _keyNormalizer = new();

        public async Task<IdentityResult> AddToPermissionAsync(string roleName, string permission)
        {
            ThrowIfDisposed();
            var role = Store.GetRole(NormalizeName(roleName));
            return role == null
                ? throw new ArgumentException($"Role {roleName} does not exist")
                : await AddToPermissionAsync(role, permission);
        }

        public async Task<IdentityResult> AddToPermissionAsync(string roleName, IEnumerable<string> permissions)
        {
            ThrowIfDisposed();
            var role = Store.GetRole(NormalizeName(roleName)) ?? throw new ArgumentException($"Role {roleName} does not exist");
            foreach (var permission in permissions)
            {
                if (!await HasPermissionAsync(role, permission))
                {
                    await AddToPermissionAsync(role, permission);
                }
            }

            return IdentityResult.Success;
        }

        public async Task<IdentityResult> AddToPermissionAsync(ApplicationRole role, string permission)
        {
            ThrowIfDisposed();
            return await Store.AddToPermissionAsync(role, permission);
        }

        public async Task<IdentityResult> RemoveFromPermissionAsync(string roleName, string permission)
        {
            ThrowIfDisposed();
            var role = Store.GetRole(NormalizeName(roleName));
            return role == null
                ? throw new ArgumentException($"Role id={roleName} does not exist")
                : await RemoveFromPermissionAsync(role, permission);
        }

        public async Task<IdentityResult> RemoveFromPermissionAsync(string roleName, IEnumerable<string> permissions)
        {
            ThrowIfDisposed();
            var role = Store.GetRole(NormalizeName(roleName)) ?? throw new ArgumentException($"Role {roleName} does not exist");
            foreach (var permission in permissions)
            {
                if (await HasPermissionAsync(role, permission))
                {
                    await RemoveFromPermissionAsync(role, permission);
                }
            }

            return IdentityResult.Success;
        }

        public async Task<IdentityResult> RemoveFromPermissionAsync(ApplicationRole role, string permission)
        {
            ThrowIfDisposed();
            return await Store.RemoveFromPermissionAsync(role, permission);
        }

        public async Task<IList<string>> GetUserPermissionsAsync(string userId)
        {
            ThrowIfDisposed();
            var user = Store.GetUser(userId);
            return user == null ? throw new ArgumentException($"User id={userId} does not exist") : await Store.GetUserPermissionsAsync(user);
        }

        public async Task<IList<string>> GetUserPermissionsAsync(ApplicationUser user)
        {
            ThrowIfDisposed();
            return await Store.GetUserPermissionsAsync(user);
        }

        //public IList<ApplicationUser> GetUsersForPermission(string permission)
        //{
        //    ThrowIfDisposed();
        //    return Store.GetUsersForPermission(permission);
        //}

        public async Task<IList<ApplicationUser>> GetUsersForPermission(string permission, string tenantId = null)
        {
            ThrowIfDisposed();
            return await Store.GetUsersForPermission(permission, tenantId);
        }

        public async Task<bool> UserHasPermissionAsync(string userId, string permission, string tenantId = null)
        {
            ThrowIfDisposed();
            return await Store.UserHasPermissionAsync(userId, permission, tenantId);
        }

        public async Task<IList<string>> GetPermissionsAsync(string roleName)
        {
            ThrowIfDisposed();
            var role = Store.GetRole(NormalizeName(roleName));
            return role == null ? throw new ArgumentException($"Role {roleName} does not exist") : await Store.GetPermissionsAsync(role);
        }

        public async Task<IList<string>> GetPermissionsAsync(ApplicationRole role)
        {
            ThrowIfDisposed();
            return await Store.GetPermissionsAsync(role);
        }

        public async Task<bool> HasPermissionAsync(string roleName, string permission)
        {
            ThrowIfDisposed();
            var role = Store.GetRole(NormalizeName(roleName)) ?? throw new ArgumentException($"Role {roleName} does not exist");
            return await Store.HasPermissionAsync(role, permission);
        }

        public async Task<bool> HasPermissionAsync(ApplicationRole role, string permission)
        {
            ThrowIfDisposed();
            return await Store.HasPermissionAsync(role, permission);
        }

        public List<string> GetPermissions()
        {
            ThrowIfDisposed();
            return [.. PAPPermissions.AllPermissions];
        }

        private string NormalizeName(string name)
            => (_keyNormalizer == null) ? name : _keyNormalizer.NormalizeName(name);
    }
}