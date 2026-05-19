using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Domain.Abstractions;

public interface ILinearMotorActuator
{

    ValueTask DriveAsync(LinearMotorPinPair pins, SteeringDirection direction, CancellationToken cancellationToken);

    ValueTask StopAsync(LinearMotorPinPair pins, CancellationToken cancellationToken);
}
