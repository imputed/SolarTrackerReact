using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCInterface.Logging;
using SolarTracker.SoCInterface.Presentation.Console;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCInterface.Presentation.Realtime;

namespace SolarTracker.SoCInterface.Presentation;

internal sealed class SoCInterfaceWorker(
    ISoCHubConnectionFactory connectionFactory,
    SoCHubMethodBindings bindings,
    ISoCPairingFlow pairingFlow,
    StartupConsoleMenu startupConsoleMenu,
    ManualSteeringConsoleMenu manualSteeringConsoleMenu,
    IHostApplicationLifetime applicationLifetime,
    IOptions<SoCInterfaceClientOptions> options,
    TimeProvider timeProvider,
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
        await using ISoCHubConnection connection = connectionFactory.Create();
        TaskCompletionSource terminalClosed = new(TaskCreationOptions.RunContinuationsAsynchronously);
        int expectedClosure = 0;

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
            terminalClosed.TrySetResult();
            if (Volatile.Read(ref expectedClosure) == 1 || stoppingToken.IsCancellationRequested)
            {
                SoCInterfaceLog.Realtime.Closed(logger, ex);
                return Task.CompletedTask;
            }

            SoCInterfaceLog.Realtime.ReconnectAttemptsExhausted(
                logger,
                SoCHubConnectionConstants.MaxRetryAttempts,
                ex);
            applicationLifetime.StopApplication();
            return Task.CompletedTask;
        };

        IDisposable[] subscriptions = connection.BindWith(bindings, stoppingToken);

        try
        {
            if (!await StartHubConnectionAsync(connection, stoppingToken).ConfigureAwait(false))
                return;

            await WaitForShutdownOrTerminalCloseAsync(terminalClosed.Task, stoppingToken).ConfigureAwait(false);
        }
        finally
        {
            Volatile.Write(ref expectedClosure, 1);

            foreach (IDisposable subscription in subscriptions)
                subscription.Dispose();

            try
            {
                await connection.StopAsync(CancellationToken.None).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                SoCInterfaceLog.Realtime.Closed(logger, ex);
            }
        }
    }

    private async Task<bool> StartHubConnectionAsync(ISoCHubConnection connection, CancellationToken stoppingToken)
    {
        SoCInterfaceLog.Realtime.Connecting(logger, options.Value.BackendUrl);

        for (int attempt = 1; attempt <= SoCHubConnectionConstants.MaxRetryAttempts; attempt++)
        {
            try
            {
                await connection.StartAsync(stoppingToken).ConfigureAwait(false);
                SoCInterfaceLog.Realtime.Connected(logger);
                return true;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return false;
            }
            catch (Exception ex)
            {
                if (attempt == SoCHubConnectionConstants.MaxRetryAttempts)
                {
                    SoCInterfaceLog.Realtime.InitialConnectGivingUp(
                        logger,
                        SoCHubConnectionConstants.MaxRetryAttempts,
                        ex);
                    applicationLifetime.StopApplication();
                    return false;
                }

                TimeSpan delay = SoCHubConnectionConstants.GetRetryDelay(attempt - 1);
                SoCInterfaceLog.Realtime.InitialConnectFailed(
                    logger,
                    attempt,
                    SoCHubConnectionConstants.MaxRetryAttempts,
                    delay.TotalSeconds,
                    ex);

                try
                {
                    await Task.Delay(delay, timeProvider, stoppingToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    return false;
                }
            }
        }

        return false;
    }

    private static async Task WaitForShutdownOrTerminalCloseAsync(Task terminalClosed, CancellationToken stoppingToken)
    {
        try
        {
            Task shutdown = Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
            await Task.WhenAny(terminalClosed, shutdown).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }
}
