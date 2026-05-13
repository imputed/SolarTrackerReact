using Microsoft.AspNetCore.SignalR;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Realtime;
using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Api.Realtime.Adapters;

/// <summary>
/// SignalR-backed adapter for <see cref="IPanelMovementExecutor"/>. Dispatches
/// a single client-result invocation of
/// <see cref="SoCInterfaceHubMethods.Client.MovePanelToTarget"/> to the SoC
/// registered for the supplied installation site, and unwraps the wire
/// response into the backend's domain <see cref="SolarPanelMoveResult"/>.
/// </summary>
internal sealed class SignalRPanelMovementExecutor(
    IHubContext<SoCInterfaceHub> hubContext,
    ISoCConnectionRegistry registry) : IPanelMovementExecutor
{
    public async ValueTask<SolarPanelMoveResult> MoveToTargetAsync(
        SolarPanel panel,
        int installationSiteId,
        double targetDegrees,
        SolarTrackingConfiguration configuration,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(panel);
        ArgumentNullException.ThrowIfNull(configuration);

        string connectionId = registry.GetConnectionIdByInstallationSite(installationSiteId)
            ?? throw new SoCDeviceNotConnectedException(installationSiteId);

        MovePanelToTargetRequest request = BuildRequest(panel, targetDegrees, configuration);

        MovePanelToTargetResponse response = await hubContext.Clients
            .Client(connectionId)
            .InvokeAsync<MovePanelToTargetResponse>(
                SoCInterfaceHubMethods.Client.MovePanelToTarget,
                request,
                cancellationToken)
            .ConfigureAwait(false);

        return ToDomain(response);
    }

    private static MovePanelToTargetRequest BuildRequest(
        SolarPanel panel,
        double targetDegrees,
        SolarTrackingConfiguration configuration)
    {
        if (panel.TiltMeasuringUnit is null)
            throw new InvalidOperationException($"Solar panel {panel.Id} is missing a tilt measuring unit.");

        MotorPinAssignment[] motors = panel.LinearMotors
            .OrderBy(static motor => motor.Id)
            .Select(static motor => new MotorPinAssignment(motor.Id, motor.MoveUpGpioPin, motor.MoveDownGpioPin))
            .ToArray();

        return new MovePanelToTargetRequest(
            TargetDegrees: targetDegrees,
            ThresholdDegrees: configuration.PositionThresholdDegrees,
            StepDurationMs: configuration.StepDurationMs,
            MaxAdjustmentSteps: configuration.MaxAdjustmentSteps,
            TiltSensorGpioPin: panel.TiltMeasuringUnit.GpioPin,
            Motors: motors);
    }

    private static SolarPanelMoveResult ToDomain(MovePanelToTargetResponse response)
    {
        TiltMeasurement measurement = new(response.FinalDegrees, response.FinalTimestampUtc);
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
