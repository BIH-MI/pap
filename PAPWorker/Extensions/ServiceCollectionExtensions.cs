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

using Microsoft.Extensions.Options;
using PAPIntegration.Checksums;
using PAPIntegration.Mapping;
using PAPIntegration.Tracing;
using PAPWorker.Mapping;
using PAPWorker.Options;
using PAPWorker.Services;

namespace PAPWorker.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddFdpgImport(this IServiceCollection services, IConfiguration configuration)
        {
            // Options
            services.Configure<KeycloakOptions>(configuration.GetSection("Keycloak"));
            services.Configure<FDPG_ApiOptions>(configuration.GetSection("FDPGApi"));
            services.Configure<FdpgImportOptions>(configuration.GetSection("FdpgImport"));

            // AutoMapper
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<FdpgImportProfile>();
            });

            // FDPG import infrastructure
            services.AddSingleton<ICorrelationIdFactory, CorrelationIdFactory>();
            services.AddSingleton<IChecksumService, Sha256ChecksumService>();

            // Auth / API access
            services.AddSingleton<ITokenService, KeycloakTokenService>();
            services.AddTransient<KeycloakAuthHandler>();

            services.AddHttpClient<IProposalService, ProposalService>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<FDPG_ApiOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = TimeSpan.FromMinutes(5);
            })
            .AddHttpMessageHandler<KeycloakAuthHandler>();

            // Import pipeline
            services.AddScoped<IProposalImportPayloadMapper, ProposalImportPayloadMapper>();
            services.AddScoped<IStagingProposalFileFactory, StagingProposalFileFactory>();
            services.AddScoped<IStagingProposalWriter, StagingProposalWriter>();
            services.AddScoped<IProposalImportService, ProposalImportService>();

            return services;
        }
    }
}
