namespace SolarTracker.Domain.Enums;

public enum SolarPanelMoveResultStatus
{
    Success,
    ThresholdNotMet,
    MovementFailed,
    MovementStepReverted,
    MovementRecoveryFailed,
}
