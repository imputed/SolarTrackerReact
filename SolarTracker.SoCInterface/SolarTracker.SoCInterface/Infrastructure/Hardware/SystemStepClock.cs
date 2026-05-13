using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware;

/// <summary>
/// Real-time implementation of <see cref="IStepClock"/> backed by
/// <see cref="Task.Delay(TimeSpan, CancellationToken)"/>. Tests substitute a
/// fake to avoid waiting in unit tests.
/// </summary>
internal sealed class SystemStepClock : IStepClock
{
    public async ValueTask WaitForStepAsync(StepDuration duration, CancellationToken cancellationToken) =>
        await Task.Delay(duration.ToTimeSpan(), cancellationToken).ConfigureAwait(false);
}
