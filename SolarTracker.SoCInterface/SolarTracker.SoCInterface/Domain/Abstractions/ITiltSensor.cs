using SolarTracker.SoCInterface.Domain.Sensing;

namespace SolarTracker.SoCInterface.Domain.Abstractions;

public interface ITiltSensor
{
    ValueTask<TiltMeasurement> ReadAsync(GpioPin pin, CancellationToken cancellationToken);
}
