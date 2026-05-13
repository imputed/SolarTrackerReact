namespace SolarTracker.SoCInterface.Domain.Steering;

/// <summary>
/// Direction in which a linear motor drives the attached solar panel.
/// </summary>
public enum SteeringDirection
{
    /// <summary>Energise the move-up pin; release the move-down pin.</summary>
    Up,

    /// <summary>Energise the move-down pin; release the move-up pin.</summary>
    Down,
}
