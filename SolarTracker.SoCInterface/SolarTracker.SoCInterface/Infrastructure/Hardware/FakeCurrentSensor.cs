using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Infrastructure.Logging;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware;

internal sealed class FakeCurrentSensor(
    TimeProvider timeProvider,
    ILogger<FakeCurrentSensor> logger) : ICurrentSensor
{
    private const double FixedMilliamps = 1250.75d;

    public ValueTask<CurrentMeasurement> ReadAsync(GpioPin pin, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InfrastructureLog.FakeCurrentRead(logger, FixedMilliamps, pin.Number);
        CurrentMeasurement measurement = CurrentMeasurement.Clamp(FixedMilliamps, timeProvider.GetUtcNow().UtcDateTime);
        return ValueTask.FromResult(measurement);
    }
}
