using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Logging;

namespace SolarTracker.Infrastructure.Services;

public sealed class PanelInstrumentationCaptureBackgroundService(
    IServiceScopeFactory scopeFactory,
    ILogger<PanelInstrumentationCaptureBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            int intervalMinutes = PanelInstrumentationCaptureScheduleConfiguration.DefaultIntervalMinutes;

            try
            {
                using IServiceScope scope = scopeFactory.CreateScope();
                var scheduleRepository =
                    scope.ServiceProvider.GetRequiredService<IPanelInstrumentationCaptureScheduleConfigurationRepository>();
                var solarPanelQueryHandler = scope.ServiceProvider.GetRequiredService<ISolarPanelQueryHandler>();
                var captureService = scope.ServiceProvider.GetRequiredService<IPanelInstrumentationCaptureService>();

                PanelInstrumentationCaptureScheduleConfiguration schedule =
                    await scheduleRepository.GetAsync(stoppingToken);
                intervalMinutes = schedule.IntervalMinutes;

                IReadOnlyList<int> solarPanelIds =
                    await solarPanelQueryHandler.ListSolarPanelIdsWithTiltAndCurrentAsync(stoppingToken);

                foreach (int solarPanelId in solarPanelIds)
                    await captureService.CaptureAsync(solarPanelId, stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                InfrastructureLog.PanelInstrumentationCaptureLoopFailed(logger, exception);
            }

            try
            {
                await Task.Delay(TimeSpan.FromMinutes(intervalMinutes), stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }
}
