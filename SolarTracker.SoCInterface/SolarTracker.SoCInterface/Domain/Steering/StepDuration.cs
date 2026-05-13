using SolarTracker.SoCInterface.Domain.Errors;

namespace SolarTracker.SoCInterface.Domain.Steering;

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
