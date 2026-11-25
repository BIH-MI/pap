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

namespace PAP.Web.Services.BackgroundServices
{
    public class StagingProposalConsumerHostedService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<StagingProposalConsumerHostedService> _logger;
        private readonly IOptions<StagingConsumerOptions> _options;
        private readonly TimeProvider _timeProvider;

        public StagingProposalConsumerHostedService(
            IServiceScopeFactory scopeFactory,
            ILogger<StagingProposalConsumerHostedService> logger,
            IOptions<StagingConsumerOptions> options,
            TimeProvider timeProvider)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _options = options;
            _timeProvider = timeProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Staging proposal consumer started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    if (!_options.Value.Enabled)
                    {
                        await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                        continue;
                    }

                    if (!IsInProcessingWindow())
                    {
                        await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                        continue;
                    }

                    using var scope = _scopeFactory.CreateScope();
                    var consumer = scope.ServiceProvider.GetRequiredService<IStagingProposalConsumer>();

                    var processed = await consumer.ProcessBatchAsync(stoppingToken);

                    if (processed == 0)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(_options.Value.PollIntervalSeconds), stoppingToken);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error in staging proposal consumer.");
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
            }

            _logger.LogInformation("Staging proposal consumer stopped.");
        }

        private bool IsInProcessingWindow()
        {
            var now = _timeProvider.GetLocalNow().Hour;

            if (_options.Value.StartHourLocal < _options.Value.EndHourLocal)
            {
                return now >= _options.Value.StartHourLocal &&
                       now < _options.Value.EndHourLocal;
            }

            return now >= _options.Value.StartHourLocal ||
                   now < _options.Value.EndHourLocal;
        }
    }
}
