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
