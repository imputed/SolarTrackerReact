using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Logging;

namespace SolarTracker.Infrastructure.Services;

public sealed class SolarPanelOptimizationBackgroundService(
    IServiceScopeFactory scopeFactory,
    ILogger<SolarPanelOptimizationBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            int intervalMinutes = SolarOptimizationScheduleConfiguration.DefaultIntervalMinutes;

            try
            {
                using IServiceScope scope = scopeFactory.CreateScope();
                var scheduleRepository = scope.ServiceProvider.GetRequiredService<ISolarOptimizationScheduleConfigurationRepository>();
                var trackingConfigurationRepository = scope.ServiceProvider.GetRequiredService<ISolarTrackingConfigurationRepository>();
                var solarPanelService = scope.ServiceProvider.GetRequiredService<ISolarPanelService>();

                var schedule = await scheduleRepository.GetAsync(cancellationToken);
                intervalMinutes = schedule.IntervalMinutes;

                IReadOnlyList<int> solarPanelIds = await trackingConfigurationRepository.ListEnabledSolarPanelIdsAsync(cancellationToken);
                var tasks = new List<Task>(solarPanelIds.Count);

                foreach (int solarPanelId in solarPanelIds)
                {
                    int capturedId = solarPanelId;
                    tasks.Add(Task.Run(async () =>
                    {
                        try
                        {
                            await solarPanelService.OptimizeAsync(capturedId, cancellationToken);
                        }
                        catch (Exception ex) when (ex is not OperationCanceledException)
                        {
                            InfrastructureLog.AutomaticOptimizationThrew(logger, capturedId, ex.Message, ex);
                        }
                    }, cancellationToken));
                }

                await Task.WhenAll(tasks);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                InfrastructureLog.AutomaticOptimizationLoopFailed(logger, exception);
            }

            try
            {
                await Task.Delay(TimeSpan.FromMinutes(intervalMinutes), cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
        }
    }
}
