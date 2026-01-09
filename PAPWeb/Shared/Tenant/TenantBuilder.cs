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

using Microsoft.Extensions.DependencyInjection.Extensions;
using PAP.Domain.Models.Identity;

namespace PAP.Web.Shared.Tenant
{
    public class TenantBuilder<T, K>
        where T : ApplicationTenant
    {
        private readonly IServiceCollection _services;

        public TenantBuilder(IServiceCollection services)
        {
            services.TryAddScoped<TenantManager>();
            services.TryAddScoped<TenantService<T, K>>();
            services.TryAddScoped<Domain.Tenant.ITenantAccessor<string>, TenantAccessor>();

            _services = services;
        }

        /// <summary>
        /// Register the tenant resolver implementation.
        /// </summary>
        /// <typeparam name="V"></typeparam>
        /// <param name="lifetime"></param>
        /// <returns></returns>
        public TenantBuilder<T, K> WithResolutionStrategy<V>(ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where V : class, ITenantResolutionStrategy
        {
            _services.TryAdd(ServiceDescriptor.Describe(typeof(ITenantResolutionStrategy), typeof(V), lifetime));
            return this;
        }

        /// <summary>
        /// Register the tenant store implementation.
        /// </summary>
        /// <typeparam name="V"></typeparam>
        /// <param name="lifetime"></param>
        /// <returns></returns>
        public TenantBuilder<T, K> WithStore<V>(ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where V : class, ITenantStore<T, K>
        {
            _services.TryAdd(ServiceDescriptor.Describe(typeof(ITenantStore<T, K>), typeof(V), lifetime));
            return this;
        }
    }
}