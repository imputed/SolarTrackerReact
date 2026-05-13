using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Infrastructure.Logging;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware;

internal sealed class FakeTiltSensor(
    TimeProvider timeProvider,
    ILogger<FakeTiltSensor> logger) : ITiltSensor
{
    private const double FixedDegrees = 45d;

    public ValueTask<TiltMeasurement> ReadAsync(GpioPin pin, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InfrastructureLog.FakeTiltRead(logger, FixedDegrees, pin.Number);
        TiltMeasurement measurement = TiltMeasurement.Clamp(FixedDegrees, timeProvider.GetUtcNow().UtcDateTime);
        return ValueTask.FromResult(measurement);
    }
}
