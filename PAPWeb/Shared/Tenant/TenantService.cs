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

namespace PAP.Web.Shared.Tenant
{
    /// <summary>
    /// Service that loads tenants from a tenantstore by given resolution strategy
    /// </summary>
    /// <typeparam name="T">Tenant type</typeparam>
    /// <typeparam name="K">Tenant id type</typeparam>
    /// <param name="tenantResolutionStrategy"></param>
    /// <param name="tenantStore"></param>
    internal class TenantService<T, K>(ITenantResolutionStrategy tenantResolutionStrategy, ITenantStore<T, K> tenantStore) where T : ApplicationTenant
    {
        /// <summary>
        /// Gets the current tenants as List 
        /// </summary>
        /// <returns>List of tenants or an empty List if there is no tenant</returns>
        public async Task<List<T>> GetTenantsAsync()
        {
            var tenantIdentifier = await tenantResolutionStrategy.GetTenantIdentifierAsync();
            return await tenantStore.GetTenantsBySelectorAsync(tenantIdentifier);
        }
    }
}