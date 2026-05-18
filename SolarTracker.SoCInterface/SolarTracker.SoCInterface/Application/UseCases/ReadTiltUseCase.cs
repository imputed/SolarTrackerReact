using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Logging;

namespace SolarTracker.SoCInterface.Application.UseCases;

internal sealed class ReadTiltUseCase(
    ITiltSensor sensor,
    IGpioPinSetProvider pinSetProvider,
    ILogger<ReadTiltUseCase> logger)
{
    internal async ValueTask<TiltMeasurement> ExecuteAsync(Guid solarModuleGuid, CancellationToken cancellationToken)
    {
        I2cSensorEndpoint endpoint = pinSetProvider.GetRequired(solarModuleGuid).TiltSensor;
        TiltMeasurement measurement = await sensor.ReadAsync(endpoint, cancellationToken).ConfigureAwait(false);
        SoCInterfaceLog.Application.ReadTilt(logger, measurement.Degrees, endpoint.MultiplexerChannel);
        return measurement;
    }
}
