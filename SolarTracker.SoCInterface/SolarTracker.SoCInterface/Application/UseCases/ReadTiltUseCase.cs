using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Application.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;

namespace SolarTracker.SoCInterface.Application.UseCases;

/// <summary>
/// Use case that reads a single tilt measurement from a GPIO pin and returns
/// it as a domain <see cref="TiltMeasurement"/>. Mapping to the wire contract
/// happens in the realtime layer.
/// </summary>
internal sealed class ReadTiltUseCase(
    ITiltSensor sensor,
    ILogger<ReadTiltUseCase> logger)
{
    internal async ValueTask<TiltMeasurement> ExecuteAsync(GpioPin pin, CancellationToken cancellationToken)
    {
        TiltMeasurement measurement = await sensor.ReadAsync(pin, cancellationToken).ConfigureAwait(false);
        ApplicationLog.ReadTilt(logger, measurement.Degrees, pin.Number);
        return measurement;
    }
}
