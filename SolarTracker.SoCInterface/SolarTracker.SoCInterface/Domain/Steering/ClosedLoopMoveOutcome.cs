namespace SolarTracker.SoCInterface.Domain.Steering;

public enum ClosedLoopMoveOutcome
{
    Success = 0,
    ThresholdNotMet = 1,
    MovementFailed = 2,
    MovementStepReverted = 3,
    MovementRecoveryFailed = 4,
}
