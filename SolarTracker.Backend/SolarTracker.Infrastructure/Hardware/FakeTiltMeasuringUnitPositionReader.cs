using Microsoft.Extensions.Logging;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;
using SolarTracker.Infrastructure.Logging;

namespace SolarTracker.Infrastructure.Hardware;

public sealed class FakeTiltMeasuringUnitPositionReader(
    ILogger<FakeTiltMeasuringUnitPositionReader> logger,
    TimeProvider timeProvider) : ITiltMeasuringUnitPositionReader
{
    public ValueTask<TiltMeasurement> GetCurrentPositionAsync(
        TiltMeasuringUnit unit,
        int installationSiteId,
        Guid solarModuleGuid,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(unit);
        cancellationToken.ThrowIfCancellationRequested();

        InfrastructureLog.SimulatingTiltRead(logger, installationSiteId, unit.Id, unit.GpioPin);

        return ValueTask.FromResult(new TiltMeasurement(45d, timeProvider.GetUtcNow().UtcDateTime));
    }
}
