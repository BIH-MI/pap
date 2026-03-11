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
            services.AddSingleton<KeycloakAuthHandler>();

            services.AddHttpClient<IProposalService, ProposalService>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<FDPG_ApiOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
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
