using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Logging;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware;

internal sealed class FakeCurrentSensor(
    TimeProvider timeProvider,
    ILogger<FakeCurrentSensor> logger) : ICurrentSensor
{
    private const double FixedMilliamps = 1250.75d;

    public ValueTask<CurrentMeasurement> ReadAsync(I2cSensorEndpoint endpoint, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SoCInterfaceLog.Infrastructure.FakeCurrentRead(logger, FixedMilliamps, endpoint.MultiplexerChannel, endpoint.DeviceAddress);
        CurrentMeasurement measurement = CurrentMeasurement.Clamp(FixedMilliamps, timeProvider.GetUtcNow().UtcDateTime);
        return ValueTask.FromResult(measurement);
    }
}
