using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Logging;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware.CurrentSensor;

internal sealed class FakeCurrentSensor(
    TimeProvider timeProvider,
    ILogger<FakeCurrentSensor> logger) : ICurrentSensor
{
    private const double FixedMilliamps = 1250.75d;
    private readonly Random _random = new();

    public ValueTask<CurrentMeasurement> ReadAsync(I2cSensorEndpoint endpoint, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var milliSeconds = _random.Next(0, 100)/100*FixedMilliamps;
        SoCInterfaceLog.Infrastructure.FakeCurrentRead(logger, milliSeconds, endpoint.MultiplexerChannel, endpoint.DeviceAddress);
        CurrentMeasurement measurement = CurrentMeasurement.Clamp(milliSeconds, timeProvider.GetUtcNow().UtcDateTime);
        return ValueTask.FromResult(measurement);
    }
}
