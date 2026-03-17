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

            return services;
        }
    }
}
