using SolarTracker.SoCInterface.Domain.Errors;

namespace SolarTracker.SoCInterface.Domain.Steering;

/// <summary>
/// Positive wait between two iterations of a closed-loop move. Wrapping the
/// raw millisecond value in a domain type makes it impossible to pass a
/// negative or zero duration into <see cref="ClosedLoopMoveBudget"/> or
/// <see cref="Abstractions.IStepClock"/>.
/// </summary>
public readonly record struct StepDuration
{
    public StepDuration(int milliseconds)
    {
        if (milliseconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(milliseconds), milliseconds, DomainTextCatalog.StepDurationMustBePositive);

        Milliseconds = milliseconds;
    }

    public int Milliseconds { get; }

    public TimeSpan ToTimeSpan() => TimeSpan.FromMilliseconds(Milliseconds);
}
