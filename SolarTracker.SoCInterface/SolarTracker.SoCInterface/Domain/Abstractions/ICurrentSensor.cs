using SolarTracker.SoCInterface.Domain.Sensing;

namespace SolarTracker.SoCInterface.Domain.Abstractions;

public interface ICurrentSensor
{
    ValueTask<CurrentMeasurement> ReadAsync(I2cSensorEndpoint endpoint, CancellationToken cancellationToken);
}
