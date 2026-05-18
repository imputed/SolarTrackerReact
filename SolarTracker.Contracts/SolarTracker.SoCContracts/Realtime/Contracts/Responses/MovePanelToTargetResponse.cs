using SolarTracker.SoCContracts.Realtime.Contracts.Enums;

namespace SolarTracker.SoCContracts.Realtime.Contracts.Responses;

public sealed record MovePanelToTargetResponse(
    PanelMoveOutcome Outcome,
    double FinalDegrees,
    DateTime FinalTimestampUtc,
    int? FailedMotorId,
    string? FailureMessage,
    string? RecoveryFailureMessage);
