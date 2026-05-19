using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Logging;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware.Actuator;

internal sealed class FakeLinearMotorActuator(ILogger<FakeLinearMotorActuator> logger) : ILinearMotorActuator
{
    public ValueTask DriveAsync(LinearMotorPinPair pins, SteeringDirection direction, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SoCInterfaceLog.Infrastructure.FakeDrive(logger, direction, pins.MoveUpPin, pins.MoveDownPin);
        return ValueTask.CompletedTask;
    }

    public ValueTask StopAsync(LinearMotorPinPair pins, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SoCInterfaceLog.Infrastructure.FakeStop(logger, pins.MoveUpPin, pins.MoveDownPin);
        return ValueTask.CompletedTask;
    }
}
