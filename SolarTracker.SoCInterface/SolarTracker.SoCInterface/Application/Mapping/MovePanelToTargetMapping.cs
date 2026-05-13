using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Application.Mapping;

/// <summary>
/// Pure translation between the closed-loop wire contracts and the SoC's
/// domain types. No I/O, no business rules; only renames and structural copies.
/// </summary>
internal static class MovePanelToTargetMapping
{
    internal static GpioPin TiltPinFrom(MovePanelToTargetRequest request) =>
        new(request.TiltSensorGpioPin);

    internal static IReadOnlyList<LinearMotor> MotorsFrom(MovePanelToTargetRequest request)
    {
        IReadOnlyList<MotorPinAssignment> assignments = request.Motors;
        LinearMotor[] motors = new LinearMotor[assignments.Count];
        for (int i = 0; i < assignments.Count; i++)
        {
            MotorPinAssignment assignment = assignments[i];
            motors[i] = new LinearMotor(assignment.MotorId, new LinearMotorPinPair(assignment.MoveUpPin, assignment.MoveDownPin));
        }
        return motors;
    }

    internal static ClosedLoopMoveBudget BudgetFrom(MovePanelToTargetRequest request) =>
        new(
            thresholdDegrees: request.ThresholdDegrees,
            stepDuration: new StepDuration(request.StepDurationMs),
            maxSteps: request.MaxAdjustmentSteps);

    internal static MovePanelToTargetResponse ToWire(ClosedLoopMoveResult result)
    {
        TiltMeasurement measurement = result.FinalMeasurement
            ?? throw new InvalidOperationException("Closed-loop result is missing the final measurement.");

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
        _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "Unknown closed-loop outcome."),
    };
}
