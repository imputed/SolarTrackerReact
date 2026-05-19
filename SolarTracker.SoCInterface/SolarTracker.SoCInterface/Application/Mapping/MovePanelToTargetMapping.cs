using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCContracts.Realtime.Contracts.Enums;
using SolarTracker.SoCContracts.Realtime.Contracts.Requests;
using SolarTracker.SoCContracts.Realtime.Contracts.Responses;

namespace SolarTracker.SoCInterface.Application.Mapping;

internal static class MovePanelToTargetMapping
{
    internal static ClosedLoopMoveBudget ToBudget(this MovePanelToTargetRequest request) =>
        new(
            thresholdDegrees: request.ThresholdDegrees,
            stepDuration: new StepDuration(request.StepDurationMs),
            maxSteps: request.MaxAdjustmentSteps);

    internal static MovePanelToTargetResponse ToWire(this ClosedLoopMoveResult result)
    {
        TiltMeasurement measurement = result.FinalMeasurement
            ?? throw new InvalidOperationException(MovePanelToTargetMappingTextCatalog.FinalMeasurementMissing);

        return new MovePanelToTargetResponse(
            Outcome: ToWireOutcome(result.Outcome),
            FinalDegrees: measurement.Degrees,
            FinalTimestampUtc: measurement.TimestampUtc,
            FailedMotorId: result.FailedMotorId,
            FailureMessage: result.FailureMessage,
            RecoveryFailureMessage: result.RecoveryFailureMessage);
    }

    private static PanelMoveOutcome ToWireOutcome(ClosedLoopMoveOutcome outcome) => outcome switch
    {
        ClosedLoopMoveOutcome.Success => PanelMoveOutcome.Success,
        ClosedLoopMoveOutcome.ThresholdNotMet => PanelMoveOutcome.ThresholdNotMet,
        ClosedLoopMoveOutcome.MovementFailed => PanelMoveOutcome.MovementFailed,
        ClosedLoopMoveOutcome.MovementStepReverted => PanelMoveOutcome.MovementStepReverted,
        ClosedLoopMoveOutcome.MovementRecoveryFailed => PanelMoveOutcome.MovementRecoveryFailed,
        _ => throw new ArgumentOutOfRangeException(
            nameof(outcome),
            outcome,
            MovePanelToTargetMappingTextCatalog.UnknownClosedLoopOutcome(outcome)),
    };
}
