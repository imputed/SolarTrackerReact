namespace SolarTracker.SoCInterface.Domain.Steering;

/// <summary>
/// Terminal status of a closed-loop move iteration. The values mirror the
/// backend's <c>SolarPanelMoveResultStatus</c> one-for-one so the wire mapping
/// is a single rename.
/// </summary>
public enum ClosedLoopMoveOutcome
{
    Success = 0,
    ThresholdNotMet = 1,
    MovementFailed = 2,
    MovementStepReverted = 3,
    MovementRecoveryFailed = 4,
}
