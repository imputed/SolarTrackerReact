using SolarTracker.SoCInterface.Domain.Sensing;

namespace SolarTracker.SoCInterface.Domain.Steering;

/// <summary>
/// Result of a closed-loop move iteration. Always carries a
/// <see cref="FinalMeasurement"/> when the iteration completed at least one
/// sensor read; failure variants additionally carry the motor that broke and a
/// diagnostic message.
/// </summary>
public sealed record ClosedLoopMoveResult
{
    private ClosedLoopMoveResult(
        ClosedLoopMoveOutcome outcome,
        TiltMeasurement? finalMeasurement,
        int? failedMotorId,
        string? failureMessage,
        string? recoveryFailureMessage)
    {
        Outcome = outcome;
        FinalMeasurement = finalMeasurement;
        FailedMotorId = failedMotorId;
        FailureMessage = failureMessage;
        RecoveryFailureMessage = recoveryFailureMessage;
    }

    public ClosedLoopMoveOutcome Outcome { get; }

    public TiltMeasurement? FinalMeasurement { get; }

    public int? FailedMotorId { get; }

    public string? FailureMessage { get; }

    public string? RecoveryFailureMessage { get; }

    public static ClosedLoopMoveResult Success(TiltMeasurement measurement) =>
        new(ClosedLoopMoveOutcome.Success, measurement, null, null, null);

    public static ClosedLoopMoveResult ThresholdNotMet(TiltMeasurement measurement) =>
        new(ClosedLoopMoveOutcome.ThresholdNotMet, measurement, null, null, null);

    public static ClosedLoopMoveResult MovementFailed(int failedMotorId, string failureMessage, TiltMeasurement lastMeasurement) =>
        new(ClosedLoopMoveOutcome.MovementFailed, lastMeasurement, failedMotorId, failureMessage, null);

    public static ClosedLoopMoveResult MovementStepReverted(int failedMotorId, string failureMessage, TiltMeasurement lastMeasurement) =>
        new(ClosedLoopMoveOutcome.MovementStepReverted, lastMeasurement, failedMotorId, failureMessage, null);

    public static ClosedLoopMoveResult MovementRecoveryFailed(
        int failedMotorId,
        string failureMessage,
        string recoveryFailureMessage,
        TiltMeasurement lastMeasurement) =>
        new(ClosedLoopMoveOutcome.MovementRecoveryFailed, lastMeasurement, failedMotorId, failureMessage, recoveryFailureMessage);
}
