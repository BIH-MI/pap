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

using Microsoft.EntityFrameworkCore;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Web.Shared.Common;

namespace PAP.Web.Shared.Tenant
{
    public class TenantStore : StoreBase<IdentityContext>, ITenantStore<ApplicationTenant, string>
    {
        public TenantStore() { }
        public TenantStore(IServiceScopeFactory scopeFactory) : this()
        {
            if (scopeFactory != null && Context == null)
            {
                Context = scopeFactory.CreateScope().ServiceProvider.GetRequiredService<IdentityContext>();
            }
        }

        public DbSet<ApplicationTenant> Tenants => Context.Set<ApplicationTenant>();
        public DbSet<ApplicationUser> Users => Context.Set<ApplicationUser>();
        public DbSet<ApplicationRole> Roles => Context.Set<ApplicationRole>();

        /// <summary>
        /// Get all tenants.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<List<ApplicationTenant>> GetTenantsAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            return await Tenants.ToListAsync(cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Get tenant object by email of user.
        /// </summary>
        /// <param name="identifier"></param>
        /// <returns></returns>
        public async Task<List<ApplicationTenant>> GetTenantsBySelectorAsync(string identifier, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(identifier);

            var user = await Users
                .Include(u => u.UserRoleTenants)
                .ThenInclude(urt => urt.Tenant)
                .FirstOrDefaultAsync(u => u.Email.Equals(identifier), cancellationToken: cancellationToken);

            return user == null
                ? throw new ArgumentNullException(nameof(identifier))
                : await Task.FromResult(user.UserRoleTenants.Select(t => t.Tenant).Distinct().ToList());
        }

        /// <summary>
        /// Get tenant id by email of user.
        /// </summary>
        /// <param name="identifier"></param>
        /// <returns></returns>
        public async Task<List<string>> GetTenantIdsBySelectorAsync(string identifier, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            var user = await Users.Include(u => u.UserRoleTenants).FirstOrDefaultAsync(u => u.Email.Equals(identifier), cancellationToken: cancellationToken);
            return user == null
                ? throw new ArgumentNullException(nameof(identifier))
                : await Task.FromResult(user.UserRoleTenants.Select(s => s.TenantId).ToList());
        }

        /// <summary>
        /// Get a tenant by id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ApplicationTenant?> GetTenantByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            return await Tenants.FindAsync([id, cancellationToken], cancellationToken: cancellationToken);
        }

        public async Task<ApplicationTenant?> GetTenantByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            return await Tenants.SingleOrDefaultAsync(t => t.Name.Equals(name), cancellationToken: cancellationToken);
        }

        public async Task<ApplicationTenant> AddAsync(ApplicationTenant tenant, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            ArgumentNullException.ThrowIfNull(tenant);

            var entry = Tenants.Add(tenant);
            await SaveChangesAsync(cancellationToken);

            return entry.Entity;
        }

        public async Task<ApplicationTenant> UpdateAsync(ApplicationTenant tenant, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            ArgumentNullException.ThrowIfNull(tenant);

            var entry = Tenants.Update(tenant);
            await SaveChangesAsync(cancellationToken);

            return entry.Entity;
        }
    }
}