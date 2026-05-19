using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Domain.Abstractions;

public interface IStepClock
{
    ValueTask WaitForStepAsync(StepDuration duration, CancellationToken cancellationToken);
}
