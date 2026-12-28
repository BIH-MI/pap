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

using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Person;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Requests;
using PAP.Web.Shared.Tenant;

namespace PAP.Web.Shared.Common
{
    public static class PapBusinessServiceCollectionExtensions
    {
        public static IServiceCollection AddPapManagersAndStores(this IServiceCollection services)
        {
            // tenants: management and the tenants of the current user or background run (query filters of the contexts)
            services.AddScoped<TenantManager>();
            services.AddScoped<Domain.Tenant.ITenantAccessor<string>, TenantAccessor>();

            // Stores (konkret!)
            services.AddScoped<TenantStore>();
            services.AddScoped<UserRoleTenantStore>();

            // Stores
            services.AddScoped<IUserRoleTenantStore, UserRoleTenantStore>();
            services.AddScoped<ProjectStore>();
            services.AddScoped<RequestStore>();
            services.AddScoped<PersonStore>();
            services.AddScoped<PermissionStore>();

            // Manager
            services.AddScoped<IUserRoleTenantManager, UserRoleTenantManager>();
            services.AddScoped<ProjectManager>();
            services.AddScoped<RequestManager>();
            services.AddScoped<PersonManager>();
            services.AddScoped<PermissionManager>();

            // project workflow
            services.AddScoped<ProjectMachine>();
            services.AddScoped<ProjectActionEvaluator>();
            services.AddScoped<CoordinatorEligibility>();

            return services;
        }
    }
}
