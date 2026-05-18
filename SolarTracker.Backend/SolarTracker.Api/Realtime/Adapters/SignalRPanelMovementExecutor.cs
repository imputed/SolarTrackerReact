using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using SolarTracker.Api.Realtime.Logging;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Realtime;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;
using SolarTracker.SoCContracts.Realtime;
using SolarTracker.SoCContracts.Realtime.Contracts.Enums;
using SolarTracker.SoCContracts.Realtime.Contracts.Requests;
using SolarTracker.SoCContracts.Realtime.Contracts.Responses;

namespace SolarTracker.Api.Realtime.Adapters;

internal sealed class SignalRPanelMovementExecutor(
    IHubContext<SoCInterfaceHub> hubContext,
    ISoCConnectionRegistry registry,
    ILogger<SignalRPanelMovementExecutor> logger) : IPanelMovementExecutor
{
    public async ValueTask<SolarPanelMoveResult> MoveToTargetAsync(
        SolarPanel panel,
        double targetDegrees,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(panel);
        ArgumentNullException.ThrowIfNull(panel.SolarTrackingConfiguration);

        var connectionId = registry.GetConnectionIdByInstallationSite(panel.InstallationSiteId);

        if (connectionId is null)
            throw new SoCDeviceNotConnectedException(panel.InstallationSiteId);

        var request = new MovePanelToTargetRequest(
            SolarPanelId: panel.Id,
            SolarModuleGuid: panel.SolarModuleGuid,
            TargetDegrees: targetDegrees,
            ThresholdDegrees: panel.SolarTrackingConfiguration.PositionThresholdDegrees,
            StepDurationMs: panel.SolarTrackingConfiguration.StepDurationMs,
            MaxAdjustmentSteps: panel.SolarTrackingConfiguration.MaxAdjustmentSteps);

        RealtimeLog.BackendQueryInvoked(
            logger,
            SoCInterfaceHubMethods.Client.MovePanelToTarget,
            panel.InstallationSiteId,
            request);

        MovePanelToTargetResponse response = await hubContext.Clients
            .Client(connectionId)
            .InvokeAsync<MovePanelToTargetResponse>(
                SoCInterfaceHubMethods.Client.MovePanelToTarget,
                request,
                cancellationToken)
            .ConfigureAwait(false);

        RealtimeLog.BackendQueryResponseReceived(
            logger,
            SoCInterfaceHubMethods.Client.MovePanelToTarget,
            panel.InstallationSiteId,
            response);

        var measurement = new TiltMeasurement(response.FinalDegrees, response.FinalTimestampUtc);
        return response.Outcome switch
        {
            PanelMoveOutcome.Success => SolarPanelMoveResult.Success(measurement),
            PanelMoveOutcome.ThresholdNotMet => SolarPanelMoveResult.ThresholdNotMet(measurement),
            PanelMoveOutcome.MovementFailed => SolarPanelMoveResult.MovementFailed(
                response.FailedMotorId ?? 0, response.FailureMessage ?? string.Empty, measurement),
            PanelMoveOutcome.MovementStepReverted => SolarPanelMoveResult.MovementStepReverted(
                response.FailedMotorId ?? 0, response.FailureMessage ?? string.Empty, measurement),
            PanelMoveOutcome.MovementRecoveryFailed => SolarPanelMoveResult.MovementRecoveryFailed(
                response.FailedMotorId ?? 0,
                response.FailureMessage ?? string.Empty,
                response.RecoveryFailureMessage ?? string.Empty,
                measurement),
            _ => throw new ArgumentOutOfRangeException(nameof(response), response.Outcome, "Unknown PanelMoveOutcome."),
        };
    }
}
