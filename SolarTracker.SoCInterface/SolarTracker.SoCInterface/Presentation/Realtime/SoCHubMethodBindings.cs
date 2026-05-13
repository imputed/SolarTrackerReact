using Microsoft.AspNetCore.SignalR.Client;
using SolarTracker.Application.Realtime;
using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.SoCInterface.Application.Mapping;
using SolarTracker.SoCInterface.Application.UseCases;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Presentation.Realtime;

internal sealed class SoCHubMethodBindings(
    ApplySteeringUseCase applySteering,
    StopSteeringUseCase stopSteering,
    ReadTiltUseCase readTilt,
    ReadPanelInstrumentationUseCase readPanelInstrumentation,
    MovePanelToTargetUseCase movePanelToTarget,
    ILogger<SoCHubMethodBindings> logger)
{
    internal IDisposable[] BindTo(HubConnection connection, CancellationToken stoppingToken)
    {
        return new[]
        {
            connection.On<SteeringPinPair>(SoCInterfaceHubMethods.Client.MoveUp, pair =>
                RunAsync(SoCInterfaceHubMethods.Client.MoveUp, () =>
                    applySteering.ExecuteAsync(pair.ToDomain(), SteeringDirection.Up, stoppingToken).AsTask())),

            connection.On<SteeringPinPair>(SoCInterfaceHubMethods.Client.MoveDown, pair =>
                RunAsync(SoCInterfaceHubMethods.Client.MoveDown, () =>
                    applySteering.ExecuteAsync(pair.ToDomain(), SteeringDirection.Down, stoppingToken).AsTask())),

            connection.On<SteeringPinPair>(SoCInterfaceHubMethods.Client.Stop, pair =>
                RunAsync(SoCInterfaceHubMethods.Client.Stop, () =>
                    stopSteering.ExecuteAsync(pair.ToDomain(), stoppingToken).AsTask())),

            connection.On<int, TiltReadResponse>(SoCInterfaceHubMethods.Client.ReadTilt, async gpioPin =>
            {
                GpioPin pin = gpioPin.ToDomainGpioPin();
                TiltMeasurement measurement = await readTilt
                    .ExecuteAsync(pin, stoppingToken)
                    .ConfigureAwait(false);
                return measurement.ToWire();
            }),

            connection.On<ReadPanelInstrumentationRequest, ReadPanelInstrumentationResponse>(
                SoCInterfaceHubMethods.Client.ReadPanelInstrumentation,
                async request =>
                    await readPanelInstrumentation.ExecuteAsync(request, stoppingToken).ConfigureAwait(false)),

            connection.On<MovePanelToTargetRequest, MovePanelToTargetResponse>(
                SoCInterfaceHubMethods.Client.MovePanelToTarget,
                async request =>
                {
                    try
                    {
                        return await movePanelToTarget.ExecuteAsync(request, stoppingToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        RealtimeLog.HandlerFailed(logger, SoCInterfaceHubMethods.Client.MovePanelToTarget, ex);
                        throw;
                    }
                }),
        };
    }

    private async Task RunAsync(string method, Func<Task> work)
    {
        try
        {
            await work().ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            RealtimeLog.HandlerFailed(logger, method, ex);
            throw;
        }
    }
}
