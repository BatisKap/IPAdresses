using IPAdresses.Application.Repository;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;

namespace IPAdresses.Application.Services
{
    public class TimedIpUpdateBackgroundService : BackgroundService
    {
        private readonly ILogger<TimedIpUpdateBackgroundService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly TimeSpan _interval = TimeSpan.FromHours(1);

        public TimedIpUpdateBackgroundService(ILogger<TimedIpUpdateBackgroundService> logger,
           IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("IP Update Background Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await UpdateIpInformation(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while updating IP information.");
                }

                await Task.Delay(_interval, stoppingToken);
            }
        }

        private async Task UpdateIpInformation(CancellationToken stoppingToken)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var httpClientService = scope.ServiceProvider.GetRequiredService<IHttpClientServiceImplementation>();
                var ipAddressRepo = scope.ServiceProvider.GetRequiredService<IIPAddressRepository>();

                bool hasMoreIps = true;
                int batchSize = 100;
                int page = 0;

                while (hasMoreIps && !stoppingToken.IsCancellationRequested)
                {
                    var ipsBatch = await ipAddressRepo.GetIpsInBatchAsync(page, batchSize);

                    if (ipsBatch == null || !ipsBatch.Any())
                    {
                        hasMoreIps = false;
                        break;
                    }

                    foreach (var ip in ipsBatch)
                    {
                        // Call IP2C service to get the latest information
                        var latestInfo = await httpClientService.Execute(ip.IP);

                        // Update the IP information in the database
                        bool updated = await ipAddressRepo.UpdateIpInfoAsync(ip, latestInfo);
                    }

                    page++;
                }
            }
        }
    }
}
