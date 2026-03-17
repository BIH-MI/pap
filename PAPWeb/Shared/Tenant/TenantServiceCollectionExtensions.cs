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
    public static class TenantServiceCollectionExtensions
    {
        /// <summary>
        /// Add the services (application specific tenant class).
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static TenantBuilder<T, string> AddMultiTenancy<T>(this IServiceCollection services)
            where T : ApplicationTenant
            => new(services);

        /// <summary>
        /// Add the services (default tenant class).
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static TenantBuilder<ApplicationTenant, string> AddMultiTenancy(this IServiceCollection services)
            => new(services);
    }
}