using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Domain.Abstractions;

/// <summary>
/// Drives the GPIO pins of a single linear motor. Implementations live in the
/// Infrastructure layer (real <c>System.Device.Gpio</c> adapter or in-process fake).
/// </summary>
public interface ILinearMotorActuator
{
    /// <summary>Energise the pin matching <paramref name="direction"/>; release the other pin.</summary>
    ValueTask DriveAsync(LinearMotorPinPair pins, SteeringDirection direction, CancellationToken cancellationToken);

    /// <summary>Drop both motor pins low.</summary>
    ValueTask StopAsync(LinearMotorPinPair pins, CancellationToken cancellationToken);
}
