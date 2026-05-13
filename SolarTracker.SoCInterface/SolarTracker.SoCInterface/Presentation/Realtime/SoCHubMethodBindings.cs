using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;
using SolarTracker.Application.Realtime;
using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.SoCInterface.Application.Mapping;
using SolarTracker.SoCInterface.Application.UseCases;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Presentation.Realtime;

/// <summary>
/// Wires the SignalR client-method invocations from the backend onto the
/// SoC's use cases. Each handler unwraps the wire payload, calls the matching
/// use case, and (for client-result methods) re-wraps the response.
/// </summary>
internal sealed class SoCHubMethodBindings(
    ApplySteeringUseCase applySteering,
    StopSteeringUseCase stopSteering,
    ReadTiltUseCase readTilt,
    MovePanelToTargetUseCase movePanelToTarget,
    ILogger<SoCHubMethodBindings> logger)
{
    internal IDisposable[] BindTo(HubConnection connection, CancellationToken stoppingToken)
    {
        return new[]
        {
            connection.On<SteeringPinPair>(SoCInterfaceHubMethods.Client.MoveUp, pair =>
                RunAsync(SoCInterfaceHubMethods.Client.MoveUp, () =>
                    applySteering.ExecuteAsync(SteeringContractMapping.ToDomain(pair), SteeringDirection.Up, stoppingToken).AsTask())),

            connection.On<SteeringPinPair>(SoCInterfaceHubMethods.Client.MoveDown, pair =>
                RunAsync(SoCInterfaceHubMethods.Client.MoveDown, () =>
                    applySteering.ExecuteAsync(SteeringContractMapping.ToDomain(pair), SteeringDirection.Down, stoppingToken).AsTask())),

            connection.On<SteeringPinPair>(SoCInterfaceHubMethods.Client.Stop, pair =>
                RunAsync(SoCInterfaceHubMethods.Client.Stop, () =>
                    stopSteering.ExecuteAsync(SteeringContractMapping.ToDomain(pair), stoppingToken).AsTask())),

            connection.On<int, TiltReadResponse>(SoCInterfaceHubMethods.Client.ReadTilt, async gpioPin =>
            {
                GpioPin pin = SteeringContractMapping.ToDomainGpioPin(gpioPin);
                TiltMeasurement measurement = await readTilt
                    .ExecuteAsync(pin, stoppingToken)
                    .ConfigureAwait(false);
                return SteeringContractMapping.ToWire(measurement);
            }),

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
