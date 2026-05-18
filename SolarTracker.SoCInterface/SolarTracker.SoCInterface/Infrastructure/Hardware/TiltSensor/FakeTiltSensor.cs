using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Logging;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware.TiltSensor;

internal sealed class FakeTiltSensor(
    TimeProvider timeProvider,
    ILogger<FakeTiltSensor> logger) : ITiltSensor
{
    private const double FixedDegrees = 45d;
    private readonly Random _random = new();

    public ValueTask<TiltMeasurement> ReadAsync(I2cSensorEndpoint endpoint, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var degrees = _random.Next(0,100)/100*FixedDegrees;
        SoCInterfaceLog.Infrastructure.FakeTiltRead(logger, degrees, endpoint.MultiplexerChannel, endpoint.DeviceAddress);
        TiltMeasurement measurement = TiltMeasurement.Clamp(degrees, timeProvider.GetUtcNow().UtcDateTime);
        return ValueTask.FromResult(measurement);
    }
}
