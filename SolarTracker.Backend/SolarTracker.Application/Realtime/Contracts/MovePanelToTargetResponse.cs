namespace SolarTracker.Application.Realtime.Contracts;

/// <summary>
/// Wire-level reply for <see cref="SoCInterfaceHubMethods.Client.MovePanelToTarget"/>.
/// Carries the final tilt measurement and, on failure, the diagnostic details
/// the backend needs to surface to its caller.
/// </summary>
/// <param name="Outcome">Terminal status of the closed-loop move.</param>
/// <param name="FinalDegrees">Last tilt reading the SoC observed, in degrees (clamped to <c>[0, 90]</c>).</param>
/// <param name="FinalTimestampUtc">UTC timestamp of <paramref name="FinalDegrees"/>.</param>
/// <param name="FailedMotorId">Set when the outcome describes a motor failure; matches a <see cref="MotorPinAssignment.MotorId"/> from the request.</param>
/// <param name="FailureMessage">Set when the outcome describes a failure; short human-readable diagnostic.</param>
/// <param name="RecoveryFailureMessage">Set only for <see cref="PanelMoveOutcome.MovementRecoveryFailed"/>; describes why the revert attempt failed.</param>
public sealed record MovePanelToTargetResponse(
    PanelMoveOutcome Outcome,
    double FinalDegrees,
    DateTime FinalTimestampUtc,
    int? FailedMotorId,
    string? FailureMessage,
    string? RecoveryFailureMessage);
