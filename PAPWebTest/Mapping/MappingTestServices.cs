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
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Web.Models.Mappers;
using PAP.Web.Models.Profiles;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Tenant;
using PAP.Web.Test.Shared.Permission;

namespace PAP.Web.Test.Mapping
{
    /// <summary>
    /// The services the mappings depend on (tenants, localisation, hashing), set up like in the application with an
    /// in-memory database. Tenants "Tenant_1" to "Tenant_99" exist, matching the values of <see cref="ObjectFiller"/>.
    /// </summary>
    public static class MappingTestServices
    {
        public static ServiceProvider Create(Action<IServiceCollection>? configure = null)
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddLocalization();
            services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["Hashing:Salt"] = "c2FsdC1mb3ItbWFwcGluZy10ZXN0cw==" })
                .Build());
            services.AddSingleton<IntHasher>();

            var databaseName = Guid.NewGuid().ToString();
            services.AddSingleton<PAP.Domain.Tenant.ITenantAccessor<string>, MyAccessor>();
            services.AddScoped(sp => new IdentityContext(
                new DbContextOptionsBuilder<IdentityContext>().UseInMemoryDatabase(databaseName).Options,
                sp.GetRequiredService<PAP.Domain.Tenant.ITenantAccessor<string>>()));
            services.AddScoped<TenantStore>();
            services.AddScoped<TenantManager>();

            services.AddPapMappers();
            services.AddAutoMapper(_ => { },
                typeof(ProjectProfile).Assembly,
                typeof(IdentityContext).Assembly,
                typeof(PAP.Resources.Resource).Assembly);

            configure?.Invoke(services);

            var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<IdentityContext>();
            for (var i = 1; i < 100; i++)
                context.Set<ApplicationTenant>().Add(new ApplicationTenant { Id = $"Tenant_{i}", Name = $"TenantName_{i}" });
            // IdentityContext.SaveChanges() currently calls itself; the async variant is correct
            context.SaveChangesAsync().GetAwaiter().GetResult();
            return provider;
        }
    }
}
