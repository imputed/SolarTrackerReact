using SolarTracker.SoCInterface.Domain.Errors;

namespace SolarTracker.SoCInterface.Domain.Steering;

/// <summary>
/// Iteration budget for a closed-loop move: how close to the target counts as
/// "done", how long each step drives, and how many steps are allowed before
/// giving up. The budget is supplied per move by the application layer; the
/// domain does not read configuration.
/// </summary>
public readonly record struct ClosedLoopMoveBudget
{
    public ClosedLoopMoveBudget(double thresholdDegrees, StepDuration stepDuration, int maxSteps)
    {
        if (thresholdDegrees < 0d || double.IsNaN(thresholdDegrees))
            throw new ArgumentOutOfRangeException(nameof(thresholdDegrees), thresholdDegrees, DomainTextCatalog.ThresholdDegreesMustBeNonNegative);
        if (maxSteps <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxSteps), maxSteps, DomainTextCatalog.MaxStepsMustBePositive);

        ThresholdDegrees = thresholdDegrees;
        StepDuration = stepDuration;
        MaxSteps = maxSteps;
    }

    public double ThresholdDegrees { get; }

    public StepDuration StepDuration { get; }

    public int MaxSteps { get; }
}
