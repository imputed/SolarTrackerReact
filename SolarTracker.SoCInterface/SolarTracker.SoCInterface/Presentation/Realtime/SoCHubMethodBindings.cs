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
                HandleMoveUpAsync(pair, stoppingToken)),

            connection.On<SteeringPinPair>(SoCInterfaceHubMethods.Client.MoveDown, pair =>
                HandleMoveDownAsync(pair, stoppingToken)),

            connection.On<SteeringPinPair>(SoCInterfaceHubMethods.Client.Stop, pair =>
                HandleStopAsync(pair, stoppingToken)),

            connection.On<int, TiltReadResponse>(SoCInterfaceHubMethods.Client.ReadTilt, gpioPin =>
                HandleReadTiltAsync(gpioPin, stoppingToken)),

            connection.On<ReadPanelInstrumentationRequest, ReadPanelInstrumentationResponse>(
                SoCInterfaceHubMethods.Client.ReadPanelInstrumentation,
                request => HandleReadPanelInstrumentationAsync(request, stoppingToken)),

            connection.On<MovePanelToTargetRequest, MovePanelToTargetResponse>(
                SoCInterfaceHubMethods.Client.MovePanelToTarget,
                request => HandleMovePanelToTargetAsync(request, stoppingToken)),
        };
    }

    internal Task HandleMoveUpAsync(SteeringPinPair pair, CancellationToken cancellationToken)
    {
        RealtimeLog.CommandReceived(logger, SoCInterfaceHubMethods.Client.MoveUp, pair);
        return RunAsync(SoCInterfaceHubMethods.Client.MoveUp, () =>
            applySteering.ExecuteAsync(pair.ToDomain(), SteeringDirection.Up, cancellationToken).AsTask());
    }

    internal Task HandleMoveDownAsync(SteeringPinPair pair, CancellationToken cancellationToken)
    {
        RealtimeLog.CommandReceived(logger, SoCInterfaceHubMethods.Client.MoveDown, pair);
        return RunAsync(SoCInterfaceHubMethods.Client.MoveDown, () =>
            applySteering.ExecuteAsync(pair.ToDomain(), SteeringDirection.Down, cancellationToken).AsTask());
    }

    internal Task HandleStopAsync(SteeringPinPair pair, CancellationToken cancellationToken)
    {
        RealtimeLog.CommandReceived(logger, SoCInterfaceHubMethods.Client.Stop, pair);
        return RunAsync(SoCInterfaceHubMethods.Client.Stop, () =>
            stopSteering.ExecuteAsync(pair.ToDomain(), cancellationToken).AsTask());
    }

    internal async Task<TiltReadResponse> HandleReadTiltAsync(int gpioPin, CancellationToken cancellationToken)
    {
        RealtimeLog.QueryReceived(logger, SoCInterfaceHubMethods.Client.ReadTilt, new { GpioPin = gpioPin });
        GpioPin pin = gpioPin.ToDomainGpioPin();
        TiltMeasurement measurement = await readTilt
            .ExecuteAsync(pin, cancellationToken)
            .ConfigureAwait(false);
        TiltReadResponse response = measurement.ToWire();
        RealtimeLog.QueryResponseReturned(logger, SoCInterfaceHubMethods.Client.ReadTilt, response);
        return response;
    }

    internal async Task<ReadPanelInstrumentationResponse> HandleReadPanelInstrumentationAsync(
        ReadPanelInstrumentationRequest request,
        CancellationToken cancellationToken)
    {
        RealtimeLog.QueryReceived(logger, SoCInterfaceHubMethods.Client.ReadPanelInstrumentation, request);
        ReadPanelInstrumentationResponse response = await readPanelInstrumentation
            .ExecuteAsync(request, cancellationToken)
            .ConfigureAwait(false);
        RealtimeLog.QueryResponseReturned(logger, SoCInterfaceHubMethods.Client.ReadPanelInstrumentation, response);
        return response;
    }

    internal async Task<MovePanelToTargetResponse> HandleMovePanelToTargetAsync(
        MovePanelToTargetRequest request,
        CancellationToken cancellationToken)
    {
        RealtimeLog.QueryReceived(logger, SoCInterfaceHubMethods.Client.MovePanelToTarget, request);
        try
        {
            MovePanelToTargetResponse response = await movePanelToTarget
                .ExecuteAsync(request, cancellationToken)
                .ConfigureAwait(false);
            RealtimeLog.QueryResponseReturned(logger, SoCInterfaceHubMethods.Client.MovePanelToTarget, response);
            return response;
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
