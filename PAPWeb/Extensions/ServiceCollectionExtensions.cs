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

using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PAP.Web.Shared.Authorization;
using RazorLight;
using RazorLight.DependencyInjection;

namespace PAP.Web.Extensions
{
    internal static class ServiceCollectionExtensions
    {
        internal static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration config)
        {
            services.AddPermissions();

            return services;
        }

        private static IServiceCollection AddPermissions(this IServiceCollection services) =>
       services
           .AddSingleton<IAuthorizationPolicyProvider, AuthorizationProvider>()
           .AddScoped<IAuthorizationHandler, PermissionHandler>()
           .AddScoped<IAuthorizationHandler, UserApprovedHandler>()
           .AddScoped<IAuthorizationHandler, SystemAdminHandler>()
           .AddScoped<Shared.Role.RoleAssignmentPolicy>();

        internal static IServiceCollection AddRazorLightEngine(this IServiceCollection services, Func<IRazorLightEngine> engineFactoryProvider)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }

            if (engineFactoryProvider == null)
            {
                throw new ArgumentNullException(nameof(engineFactoryProvider));
            }

            services.AddSingleton<PropertyInjector>();
            services.TryAddSingleton<IEngineHandler>(p =>
                throw new InvalidOperationException($"This exception can only occur if you inject {nameof(IEngineHandler)} directly using {nameof(ServiceCollectionExtensions)}.{nameof(AddRazorLightEngine)}"));
            services.TryAddSingleton(p =>
            {
                var engine = engineFactoryProvider();
                AddEngineRenderCallbacks(engine, p);

                return engine;
            });

            return services;
        }

        private static void AddEngineRenderCallbacks(IRazorLightEngine engine, IServiceProvider services)
        {
            var injector = services.GetRequiredService<PropertyInjector>();

            engine.Options.PreRenderCallbacks.Add(template => injector.Inject(template));
        }
    }
}