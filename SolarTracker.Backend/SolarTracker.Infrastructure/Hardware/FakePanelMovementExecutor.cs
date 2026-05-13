using Microsoft.Extensions.Logging;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;
using SolarTracker.Infrastructure.Logging;

namespace SolarTracker.Infrastructure.Hardware;

/// <summary>
/// In-process fake of <see cref="IPanelMovementExecutor"/> for development and
/// CI runs without a connected SoC. Logs the intended move and reports success
/// at the requested target tilt; never simulates failure variants.
/// </summary>
public sealed class FakePanelMovementExecutor(
    TimeProvider timeProvider,
    ILogger<FakePanelMovementExecutor> logger) : IPanelMovementExecutor
{
    public ValueTask<SolarPanelMoveResult> MoveToTargetAsync(
        SolarPanel panel,
        int installationSiteId,
        double targetDegrees,
        SolarTrackingConfiguration configuration,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(panel);
        ArgumentNullException.ThrowIfNull(configuration);
        cancellationToken.ThrowIfCancellationRequested();

        InfrastructureLog.SimulatingPanelMove(logger, installationSiteId, panel.Id, targetDegrees);

        TiltMeasurement measurement = new(targetDegrees, timeProvider.GetUtcNow().UtcDateTime);
        return ValueTask.FromResult(SolarPanelMoveResult.Success(measurement));
    }
}
