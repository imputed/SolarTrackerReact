using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCInterface.Presentation.Realtime;

namespace SolarTracker.SoCInterface.Presentation;

/// <summary>
/// Background service that owns the lifecycle of the singleton
/// <see cref="HubConnection"/>: bind handlers, start, surface lifecycle events,
/// and stop cleanly on shutdown.
/// </summary>
internal sealed partial class SoCInterfaceWorker(
    SoCHubConnectionFactory connectionFactory,
    SoCHubMethodBindings bindings,
    IOptions<SoCInterfaceClientOptions> options,
    ILogger<SoCInterfaceWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        LogWorkerStarted();

        await using HubConnection connection = connectionFactory.Create();

        connection.Reconnecting += ex =>
        {
            RealtimeLog.Reconnecting(logger, ex);
            return Task.CompletedTask;
        };
        connection.Reconnected += connectionId =>
        {
            RealtimeLog.Reconnected(logger, connectionId);
            return Task.CompletedTask;
        };
        connection.Closed += ex =>
        {
            RealtimeLog.Closed(logger, ex);
            return Task.CompletedTask;
        };

        IDisposable[] subscriptions = bindings.BindTo(connection, stoppingToken);

        try
        {
            RealtimeLog.Connecting(logger, options.Value.BackendUrl);
            try
            {
                await connection.StartAsync(stoppingToken).ConfigureAwait(false);
                RealtimeLog.Connected(logger);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                RealtimeLog.InitialConnectFailed(logger, ex);
            }

            try
            {
                await Task.Delay(Timeout.Infinite, stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
            }
        }
        finally
        {
            foreach (IDisposable subscription in subscriptions)
                subscription.Dispose();

            try
            {
                await connection.StopAsync(CancellationToken.None).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                RealtimeLog.Closed(logger, ex);
            }

            LogWorkerStopped();
        }
    }

    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "SoCInterface worker started.")]
    private partial void LogWorkerStarted();

    [LoggerMessage(EventId = 2, Level = LogLevel.Information, Message = "SoCInterface worker stopped.")]
    private partial void LogWorkerStopped();
}
