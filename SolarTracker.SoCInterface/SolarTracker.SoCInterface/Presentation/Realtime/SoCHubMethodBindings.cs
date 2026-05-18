using Microsoft.AspNetCore.SignalR.Client;
using SolarTracker.SoCInterface.Application.Mapping;
using SolarTracker.SoCInterface.Application.UseCases;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Logging;
using SolarTracker.SoCContracts.Realtime;
using SolarTracker.SoCContracts.Realtime.Contracts.Requests;
using SolarTracker.SoCContracts.Realtime.Contracts.Responses;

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
            connection.On<LinearMotorHardwareRequest>(SoCInterfaceHubMethods.Client.MoveUp, request =>
                HandleMoveUpAsync(request, stoppingToken)),

            connection.On<LinearMotorHardwareRequest>(SoCInterfaceHubMethods.Client.MoveDown, request =>
                HandleMoveDownAsync(request, stoppingToken)),

            connection.On<LinearMotorHardwareRequest>(SoCInterfaceHubMethods.Client.Stop, request =>
                HandleStopAsync(request, stoppingToken)),

            connection.On<SolarPanelHardwareRequest, TiltReadResponse>(SoCInterfaceHubMethods.Client.ReadTilt, request =>
                HandleReadTiltAsync(request, stoppingToken)),

            connection.On<ReadPanelInstrumentationRequest, ReadPanelInstrumentationResponse>(
                SoCInterfaceHubMethods.Client.ReadPanelInstrumentation,
                request => HandleReadPanelInstrumentationAsync(request, stoppingToken)),

            connection.On<MovePanelToTargetRequest, MovePanelToTargetResponse>(
                SoCInterfaceHubMethods.Client.MovePanelToTarget,
                request => HandleMovePanelToTargetAsync(request, stoppingToken)),
        };
    }

    internal Task HandleMoveUpAsync(LinearMotorHardwareRequest request, CancellationToken cancellationToken)
    {
        SoCInterfaceLog.Realtime.CommandReceived(logger, SoCInterfaceHubMethods.Client.MoveUp, request);
        return RunAsync(SoCInterfaceHubMethods.Client.MoveUp, () =>
            applySteering.ExecuteAsync(
                request.SolarModuleGuid,
                request.LinearMotorId,
                SteeringDirection.Up,
                cancellationToken).AsTask());
    }

    internal Task HandleMoveDownAsync(LinearMotorHardwareRequest request, CancellationToken cancellationToken)
    {
        SoCInterfaceLog.Realtime.CommandReceived(logger, SoCInterfaceHubMethods.Client.MoveDown, request);
        return RunAsync(SoCInterfaceHubMethods.Client.MoveDown, () =>
            applySteering.ExecuteAsync(
                request.SolarModuleGuid,
                request.LinearMotorId,
                SteeringDirection.Down,
                cancellationToken).AsTask());
    }

    internal Task HandleStopAsync(LinearMotorHardwareRequest request, CancellationToken cancellationToken)
    {
        SoCInterfaceLog.Realtime.CommandReceived(logger, SoCInterfaceHubMethods.Client.Stop, request);
        return RunAsync(SoCInterfaceHubMethods.Client.Stop, () =>
            stopSteering.ExecuteAsync(request.SolarModuleGuid, request.LinearMotorId, cancellationToken).AsTask());
    }

    internal async Task<TiltReadResponse> HandleReadTiltAsync(
        SolarPanelHardwareRequest request,
        CancellationToken cancellationToken)
    {
        SoCInterfaceLog.Realtime.QueryReceived(logger, SoCInterfaceHubMethods.Client.ReadTilt, request);
        TiltMeasurement measurement = await readTilt
            .ExecuteAsync(request.SolarModuleGuid, cancellationToken)
            .ConfigureAwait(false);
        TiltReadResponse response = measurement.ToWire();
        SoCInterfaceLog.Realtime.QueryResponseReturned(logger, SoCInterfaceHubMethods.Client.ReadTilt, response);
        return response;
    }

    internal async Task<ReadPanelInstrumentationResponse> HandleReadPanelInstrumentationAsync(
        ReadPanelInstrumentationRequest request,
        CancellationToken cancellationToken)
    {
        SoCInterfaceLog.Realtime.QueryReceived(logger, SoCInterfaceHubMethods.Client.ReadPanelInstrumentation, request);
        ReadPanelInstrumentationResponse response = await readPanelInstrumentation
            .ExecuteAsync(request, cancellationToken)
            .ConfigureAwait(false);
        SoCInterfaceLog.Realtime.QueryResponseReturned(logger, SoCInterfaceHubMethods.Client.ReadPanelInstrumentation, response);
        return response;
    }

    internal async Task<MovePanelToTargetResponse> HandleMovePanelToTargetAsync(
        MovePanelToTargetRequest request,
        CancellationToken cancellationToken)
    {
        SoCInterfaceLog.Realtime.QueryReceived(logger, SoCInterfaceHubMethods.Client.MovePanelToTarget, request);
        try
        {
            MovePanelToTargetResponse response = await movePanelToTarget
                .ExecuteAsync(request, cancellationToken)
                .ConfigureAwait(false);
            SoCInterfaceLog.Realtime.QueryResponseReturned(logger, SoCInterfaceHubMethods.Client.MovePanelToTarget, response);
            return response;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            SoCInterfaceLog.Realtime.HandlerFailed(logger, SoCInterfaceHubMethods.Client.MovePanelToTarget, ex);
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
            SoCInterfaceLog.Realtime.HandlerFailed(logger, method, ex);
            throw;
        }
    }
}
