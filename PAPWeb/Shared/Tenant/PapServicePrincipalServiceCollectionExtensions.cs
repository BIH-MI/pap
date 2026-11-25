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

using PAP.Web.Services.BackgroundServices;
using PAP.Web.Shared.Claims;
using PAP.Web.Shared.Person;
using PAP.Web.Shared.User;

namespace PAP.Web.Shared.Tenant
{
    public static class PapServicePrincipalServiceCollectionExtensions
    {
        public static IServiceCollection AddPapServicePrincipals(this IServiceCollection services)
        {
            // provides access to principal and connects Person to principal (user or service)
            services.AddScoped<ICurrentPrincipalAccessor, CurrentPrincipalAccessor>();
            services.AddScoped<IPersonResolver, PersonResolver>();

            services.AddScoped<IServicePrincipalRoleTenantManager, ServicePrincipalRoleTenantManager>();
            services.AddScoped<IServicePrincipalClaimsFactory, ServicePrincipalClaimsFactory>();

            services.AddScoped<IServicePrincipalStore, ServicePrincipalStore>();
            services.AddScoped<IServicePrincipalExecutionScopeFactory, ServicePrincipalExecutionScopeFactory>();

            return services;
        }
    }
}
