using Microsoft.Extensions.Logging;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;
using SolarTracker.Infrastructure.Logging;

namespace SolarTracker.Infrastructure.Hardware;

/// <summary>
/// In-process fake of <see cref="ITiltMeasuringUnitPositionReader"/> used when
/// the backend runs without a connected SoC. Always returns a constant 45°
/// tilt so deterministic smoke tests can exercise the closed-loop logic.
/// </summary>
public sealed class FakeTiltMeasuringUnitPositionReader(
    ILogger<FakeTiltMeasuringUnitPositionReader> logger,
    TimeProvider timeProvider) : ITiltMeasuringUnitPositionReader
{
    public ValueTask<TiltMeasurement> GetCurrentPositionAsync(
        TiltMeasuringUnit unit,
        int installationSiteId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(unit);
        cancellationToken.ThrowIfCancellationRequested();

        InfrastructureLog.SimulatingTiltRead(logger, installationSiteId, unit.Id, unit.GpioPin);

        return ValueTask.FromResult(new TiltMeasurement(45d, timeProvider.GetUtcNow().UtcDateTime));
    }
}
