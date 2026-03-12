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

using PAPWorker.Services;

namespace PAPWorker.Workers
{
    public sealed class FdpgWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<FdpgWorker> _logger;

        private volatile bool _paused;

        public bool IsPaused => _paused;

        public FdpgWorker(
            IServiceProvider serviceProvider,
            ILogger<FdpgWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public void Pause()
        {
            _paused = true;
            _logger.LogInformation("Worker paused.");
        }

        public void Resume()
        {
            _paused = false;
            _logger.LogInformation("Worker resumed.");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("FDPG worker started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                if (_paused)
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    continue;
                }

                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var importService = scope.ServiceProvider.GetRequiredService<IProposalImportService>();

                    await importService.ImportPendingProposalsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while importing proposals.");
                }

                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }
}
