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
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Web.Shared.Common;

namespace PAP.Web.Shared.Tenant
{
    public class TenantManager(IServiceScopeFactory scopeFactory) : ManagerBase<IdentityContext, TenantStore>(scopeFactory)
    {
        public const string TENANT_BIOBANK = "Biobank";
        public const string TENANT_DIZ = "DIZ";
        public const string TENANT_BIODIZ = "BiobankDIZ";

        public async Task<ApplicationTenant> AddAsync(ApplicationTenant tenant)
        {
            ThrowIfDisposed();
            return await Store.AddAsync(tenant);
        }

        public async Task<List<ApplicationTenant>> GetAllAsync()
        {
            ThrowIfDisposed();
            return await Store.GetTenantsAsync();
        }

        public async Task<ApplicationTenant> UpdateAsync(ApplicationTenant tenant)
        {
            ThrowIfDisposed();
            return await Store.UpdateAsync(tenant);
        }

        public async Task<List<ApplicationTenant>?> GetByEmailAsync(string email)
        {
            ThrowIfDisposed();
            return await Store.GetTenantsBySelectorAsync(email);
        }

        public async Task<ApplicationTenant?> GetByIdAsync(string id)
        {
            ThrowIfDisposed();
            return await Store.GetTenantByIdAsync(id);
        }

        public async Task<ApplicationTenant?> GetByNameAsync(string name)
        {
            ThrowIfDisposed();
            return await Store.GetTenantByNameAsync(name);
        }

        public async Task<bool> HasTenantAsync(string userId, string tenantName)
        {
            ThrowIfDisposed();

            var user = await Store.Users
                .Where(u => u.Id == userId)
                .FirstOrDefaultAsync();

            if (user is null)
            {
                throw new InvalidOperationException($"User {user} not found");
            }

            return await HasTenantAsync(user, tenantName);
        }

        public async Task<bool> HasTenantAsync(ApplicationUser user, string tenantName)
        {
            ThrowIfDisposed();
            if (user is null)
            {
                throw new InvalidOperationException($"User {user} not found");
            }

            return await Task.FromResult(user.UserRoleTenants.Any(u => u.Tenant.Name == tenantName));
        }

        public virtual async Task<ApplicationTenant> RemoveFromTenantAsync(ApplicationUser user, string tenant)
        {
            ThrowIfDisposed();
            if (user is null)
            {
                throw new InvalidOperationException($"User {user} not found");
            }

            var tenantAssignments = user.UserRoleTenants.Where(urt => urt.Tenant.Name == tenant).ToList();
            if (tenantAssignments.Count < 1)
            {
                throw new InvalidOperationException($"Tenant {tenant} not found");
            }

            var tenantRemove = tenantAssignments[0].Tenant;

            tenantAssignments.ForEach(roleAssignmentsToRemove =>
            {
                tenantRemove.UserRoleTenants.Remove(roleAssignmentsToRemove);
            });

            return await UpdateAsync(tenantRemove); // calls SaveChangesAsync internally
        }

        public virtual async Task<IdentityResult> RemoveFromTenantsAsync(string userId, IEnumerable<string> tenants)
        {
            ThrowIfDisposed();
            var user = await Store.Users
                .Where(u => u.Id == userId)
                .FirstOrDefaultAsync();

            ArgumentNullException.ThrowIfNull(user);
            ArgumentNullException.ThrowIfNull(tenants);

            return await RemoveFromTenantsAsync(user, tenants);
        }

        public virtual async Task<IdentityResult> RemoveFromTenantsAsync(ApplicationUser user, IEnumerable<string> tenants)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(user);
            ArgumentNullException.ThrowIfNull(tenants);

            foreach (var tenant in tenants)
            {
                if (!await HasTenantAsync(user, tenant))
                {
                    return IdentityResult.Failed(new IdentityError() { Description = "User does not have tenant" });
                }

                await RemoveFromTenantAsync(user, tenant);
            }

            return IdentityResult.Success;
        }

        public async Task<IdentityResult> AddToTenantAsync(string userId, string tenantName, string stdRoleName)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(userId);
            ArgumentNullException.ThrowIfNull(tenantName);

            var user = await Store.Users
                .Where(u => u.Id == userId)
                .FirstOrDefaultAsync();

            ArgumentNullException.ThrowIfNull(user);
            try
            {
                return await AddToTenantAsync(user, tenantName, stdRoleName);
            }
            catch (Exception e)
            {
                return IdentityResult.Failed(new IdentityError() { Description = e.Message });
            }
        }

        public virtual async Task<IdentityResult> AddToTenantAsync(ApplicationUser user, string tenant, string stdRoleName)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(user);
            if (await HasTenantAsync(user, tenant))
            {
                return IdentityResult.Failed(new IdentityError() { Description = "Tenant already connected" });
            }

            var tenantAdd = await Store.GetTenantByNameAsync(tenant);
            if (tenantAdd is null)
            {
                throw new InvalidOperationException($"Tenant {tenantAdd} not found");
            }

            // get stadard role for tenant
            var role = await Store.Roles.Where(r => r.Name == stdRoleName).FirstOrDefaultAsync();

            if (role is not null)
            {
                tenantAdd.UserRoleTenants.Add(new ApplicationUserRoleTenant() { User = user, Tenant = tenantAdd, Role = role });

                await UpdateAsync(tenantAdd); // calls SaveChangesAsync internally

                return IdentityResult.Success;
            }

            // role not found 
            return IdentityResult.Failed(new IdentityError() { Description = $"Role {stdRoleName} not found" });
        }

        public virtual async Task<IdentityResult> AddToTenantsAsync(string userId, IEnumerable<string> tenants, string stdRoleName)
        {
            ThrowIfDisposed();
            var user = await Store.Users
                .Where(u => u.Id == userId)
                .FirstOrDefaultAsync();

            ArgumentNullException.ThrowIfNull(user);
            ArgumentNullException.ThrowIfNull(tenants);

            return await AddToTenantsAsync(user, tenants, stdRoleName);
        }

        public virtual async Task<IdentityResult> AddToTenantsAsync(ApplicationUser user, IEnumerable<string> tenants, string stdRoleName)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(user);
            ArgumentNullException.ThrowIfNull(tenants);

            foreach (var tenant in tenants.Distinct())
            {
                if (await HasTenantAsync(user, tenant))
                {
                    return IdentityResult.Failed(new IdentityError() { Description = "Tenant already connected" });
                }

                await AddToTenantAsync(user, tenant, stdRoleName);
            }

            return IdentityResult.Success;
        }
    }
}