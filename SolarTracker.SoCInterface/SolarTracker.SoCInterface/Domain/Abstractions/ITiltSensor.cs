using SolarTracker.SoCInterface.Domain.Sensing;

namespace SolarTracker.SoCInterface.Domain.Abstractions;

/// <summary>
/// Reads a single tilt measurement from a GPIO pin. Implementations live in the
/// Infrastructure layer.
/// </summary>
public interface ITiltSensor
{
    ValueTask<TiltMeasurement> ReadAsync(GpioPin pin, CancellationToken cancellationToken);
}
