namespace SolarTracker.Application.Realtime.Contracts;

public enum PanelMoveOutcome
{

    Success = 0,

    ThresholdNotMet = 1,

    MovementFailed = 2,

    MovementStepReverted = 3,

    MovementRecoveryFailed = 4,
}
