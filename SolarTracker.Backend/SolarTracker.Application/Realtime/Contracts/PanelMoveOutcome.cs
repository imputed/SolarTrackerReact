namespace SolarTracker.Application.Realtime.Contracts;

/// <summary>
/// Terminal outcome of a single <see cref="SoCInterfaceHubMethods.Client.MovePanelToTarget"/> invocation.
/// Mirrors the backend's domain status one-for-one.
/// </summary>
public enum PanelMoveOutcome
{
    /// <summary>The panel reached the target within the threshold.</summary>
    Success = 0,

    /// <summary>The maximum number of iterations was exhausted before the threshold was met.</summary>
    ThresholdNotMet = 1,

    /// <summary>A motor failed before any motor had been moved in the current step.</summary>
    MovementFailed = 2,

    /// <summary>A motor failed mid-step; the SoC successfully reverted the previously moved motors.</summary>
    MovementStepReverted = 3,

    /// <summary>A motor failed mid-step and the SoC's revert attempt also failed; hardware state is undefined.</summary>
    MovementRecoveryFailed = 4,
}
