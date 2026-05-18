namespace SolarTracker.SoCContracts.Realtime.Contracts;

public sealed record MovePanelToTargetResponse(
    PanelMoveOutcome Outcome,
    double FinalDegrees,
    DateTime FinalTimestampUtc,
    int? FailedMotorId,
    string? FailureMessage,
    string? RecoveryFailureMessage);
