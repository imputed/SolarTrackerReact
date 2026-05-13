using SolarTracker.SoCInterface.Domain.Sensing;

namespace SolarTracker.SoCInterface.Domain.Abstractions;

public interface ICurrentSensor
{
    ValueTask<CurrentMeasurement> ReadAsync(GpioPin pin, CancellationToken cancellationToken);
}
