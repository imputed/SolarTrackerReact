using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware;

internal sealed class SystemStepClock : IStepClock
{
    public async ValueTask WaitForStepAsync(StepDuration duration, CancellationToken cancellationToken) =>
        await Task.Delay(duration.ToTimeSpan(), cancellationToken).ConfigureAwait(false);
}
