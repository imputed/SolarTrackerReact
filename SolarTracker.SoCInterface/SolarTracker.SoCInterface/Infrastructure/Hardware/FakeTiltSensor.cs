using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Logging;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware;

internal sealed class FakeTiltSensor(
    TimeProvider timeProvider,
    ILogger<FakeTiltSensor> logger) : ITiltSensor
{
    private const double FixedDegrees = 45d;

    public ValueTask<TiltMeasurement> ReadAsync(I2cSensorEndpoint endpoint, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SoCInterfaceLog.Infrastructure.FakeTiltRead(logger, FixedDegrees, endpoint.MultiplexerChannel, endpoint.DeviceAddress);
        TiltMeasurement measurement = TiltMeasurement.Clamp(FixedDegrees, timeProvider.GetUtcNow().UtcDateTime);
        return ValueTask.FromResult(measurement);
    }
}
