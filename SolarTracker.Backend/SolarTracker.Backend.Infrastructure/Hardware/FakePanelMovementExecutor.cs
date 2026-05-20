using Microsoft.Extensions.Logging;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;
using SolarTracker.Infrastructure.Logging;

namespace SolarTracker.Infrastructure.Hardware;

public sealed class FakePanelMovementExecutor(
    TimeProvider timeProvider,
    ILogger<FakePanelMovementExecutor> logger) : IPanelMovementExecutor
{
    public ValueTask<SolarPanelMoveResult> MoveToTargetAsync(
        SolarPanel panel,
        double targetDegrees,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(panel);
        ArgumentNullException.ThrowIfNull(panel.SolarTrackingConfiguration);
        cancellationToken.ThrowIfCancellationRequested();

        InfrastructureLog.SimulatingPanelMove(logger, panel.InstallationSiteId, panel.Id, targetDegrees);

        TiltMeasurement measurement = new(targetDegrees, timeProvider.GetUtcNow().UtcDateTime);
        return ValueTask.FromResult(SolarPanelMoveResult.Success(measurement));
    }
}