using PAP.Web.Shared.User;

namespace PAP.Web.Services.BackgroundServices
{
    public static class PapBackgroundServiceCollectionExtensions
    {
        public static IServiceCollection AddPapBackgroundConsumers(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<StagingConsumerOptions>(
                configuration.GetSection("StagingConsumer"));

            services.AddSingleton<IBackgroundExecutionContextAccessor, BackgroundExecutionContextAccessor>();

            services.AddScoped<IServicePrincipalStore, ServicePrincipalStore>();
            services.AddScoped<IServicePrincipalExecutionScopeFactory, ServicePrincipalExecutionScopeFactory>();

            services.AddScoped<IStagingProposalConsumer, StagingProposalConsumer>();

            services.AddHostedService<StagingProposalConsumerHostedService>();

            return services;
        }
    }
}
