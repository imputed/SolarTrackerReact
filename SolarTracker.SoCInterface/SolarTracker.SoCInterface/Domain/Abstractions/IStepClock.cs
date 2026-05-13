using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Domain.Abstractions;

/// <summary>
/// Suspends a closed-loop move iteration for the configured step duration.
/// Implementations live in the Infrastructure layer so the Domain stays free of
/// <c>Task.Delay</c> / <c>Stopwatch</c> calls and tests can substitute deterministic doubles.
/// </summary>
public interface IStepClock
{
    ValueTask WaitForStepAsync(StepDuration duration, CancellationToken cancellationToken);
}
