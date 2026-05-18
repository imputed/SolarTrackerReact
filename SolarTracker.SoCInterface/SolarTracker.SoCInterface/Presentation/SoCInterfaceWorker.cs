using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCInterface.Logging;
using SolarTracker.SoCInterface.Presentation.Console;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCInterface.Presentation.Realtime;

namespace SolarTracker.SoCInterface.Presentation;

internal sealed class SoCInterfaceWorker(
    SoCHubConnectionFactory connectionFactory,
    SoCHubMethodBindings bindings,
    PairingFlow pairingFlow,
    StartupConsoleMenu startupConsoleMenu,
    ManualSteeringConsoleMenu manualSteeringConsoleMenu,
    IHostApplicationLifetime applicationLifetime,
    IOptions<SoCInterfaceClientOptions> options,
    ILogger<SoCInterfaceWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        SoCInterfaceLog.Worker.Started(logger);

        try
        {
            StartupMenuSelection selection = startupConsoleMenu.ReadSelection();
            if (selection == StartupMenuSelection.ManualSteering)
            {
                await manualSteeringConsoleMenu.RunAsync(stoppingToken).ConfigureAwait(false);
                applicationLifetime.StopApplication();
                return;
            }

            await pairingFlow.RunAsync(stoppingToken).ConfigureAwait(false);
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
            SoCInterfaceLog.Worker.Stopped(logger);
        }
    }

    private async Task RunHubLoopAsync(CancellationToken stoppingToken)
    {
        await using HubConnection connection = connectionFactory.Create();

        connection.Reconnecting += ex =>
        {
            SoCInterfaceLog.Realtime.Reconnecting(logger, ex);
            return Task.CompletedTask;
        };
        connection.Reconnected += connectionId =>
        {
            SoCInterfaceLog.Realtime.Reconnected(logger, connectionId);
            return Task.CompletedTask;
        };
        connection.Closed += ex =>
        {
            SoCInterfaceLog.Realtime.Closed(logger, ex);
            return Task.CompletedTask;
        };

        IDisposable[] subscriptions = bindings.BindTo(connection, stoppingToken);

        try
        {
            SoCInterfaceLog.Realtime.Connecting(logger, options.Value.BackendUrl);
            try
            {
                await connection.StartAsync(stoppingToken).ConfigureAwait(false);
                SoCInterfaceLog.Realtime.Connected(logger);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                SoCInterfaceLog.Realtime.InitialConnectFailed(logger, ex);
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
                SoCInterfaceLog.Realtime.Closed(logger, ex);
            }
        }
    }
}
