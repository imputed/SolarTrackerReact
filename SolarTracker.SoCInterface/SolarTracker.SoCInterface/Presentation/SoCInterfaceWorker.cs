using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Application.Logging;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCInterface.Presentation.Realtime;

namespace SolarTracker.SoCInterface.Presentation;

internal sealed partial class SoCInterfaceWorker(
    SoCHubConnectionFactory connectionFactory,
    SoCHubMethodBindings bindings,
    IDeviceTokenStore tokenStore,
    DeviceTokenHolder tokenHolder,
    PairingFlow pairingFlow,
    IHostApplicationLifetime applicationLifetime,
    IOptions<SoCInterfaceClientOptions> options,
    ILogger<SoCInterfaceWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        LogWorkerStarted();

        try
        {
            if (!await EnsureDeviceTokenAsync(stoppingToken).ConfigureAwait(false))
                return;

            await RunHubLoopAsync(stoppingToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (BackendUnreachableException)
        {
            applicationLifetime.StopApplication();
        }
        finally
        {
            LogWorkerStopped();
        }
    }

    private async Task<bool> EnsureDeviceTokenAsync(CancellationToken stoppingToken)
    {
        string explicitToken = options.Value.DeviceToken;
        if (!string.IsNullOrWhiteSpace(explicitToken))
        {
            tokenHolder.Set(explicitToken);
            ApplicationLog.DeviceTokenLoadedFromConfiguration(logger);
            return true;
        }

        string? persisted = await tokenStore.TryLoadAsync(stoppingToken).ConfigureAwait(false);
        if (!string.IsNullOrWhiteSpace(persisted))
        {
            tokenHolder.Set(persisted);
            ApplicationLog.DeviceTokenLoadedFromStore(logger);
            return true;
        }

        await pairingFlow.RunAsync(stoppingToken).ConfigureAwait(false);
        return tokenHolder.Current is not null;
    }

    private async Task RunHubLoopAsync(CancellationToken stoppingToken)
    {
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
        }
    }

    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "SoCInterface worker started.")]
    private partial void LogWorkerStarted();

    [LoggerMessage(EventId = 2, Level = LogLevel.Information, Message = "SoCInterface worker stopped.")]
    private partial void LogWorkerStopped();
}
