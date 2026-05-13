using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Infrastructure.Logging;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware;

/// <summary>
/// In-process fake actuator used for workstation development and unit tests.
/// Performs no GPIO and only emits structured debug logs.
/// </summary>
internal sealed class FakeLinearMotorActuator(ILogger<FakeLinearMotorActuator> logger) : ILinearMotorActuator
{
    public ValueTask DriveAsync(LinearMotorPinPair pins, SteeringDirection direction, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InfrastructureLog.FakeDrive(logger, direction, pins.MoveUpPin, pins.MoveDownPin);
        return ValueTask.CompletedTask;
    }

    public ValueTask StopAsync(LinearMotorPinPair pins, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InfrastructureLog.FakeStop(logger, pins.MoveUpPin, pins.MoveDownPin);
        return ValueTask.CompletedTask;
    }
}
