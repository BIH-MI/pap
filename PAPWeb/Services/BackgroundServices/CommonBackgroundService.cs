
namespace PAP.Web.Services.BackgroundServices
{
    public class CommonBackgroundService : BackgroundService
    {
        private readonly ILogger<CommonBackgroundService> _logger;

        public CommonBackgroundService(ILogger<CommonBackgroundService> logger)
        {
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Timed Background Service running.");

            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Timed Background Service is working.");
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }

            _logger.LogInformation("Timed Background Service is stopping.");
        }
    }
}