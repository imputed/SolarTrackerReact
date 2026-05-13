using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Domain.Abstractions;

/// <summary>
/// Runs the closed-loop move for a single <see cref="SolarPanel"/> on the SoC.
/// The backend dispatches one call per panel and receives the terminal outcome
/// (success, threshold-not-met, or a motor failure with diagnostics).
/// </summary>
public interface IPanelMovementExecutor
{
    ValueTask<SolarPanelMoveResult> MoveToTargetAsync(
        SolarPanel panel,
        int installationSiteId,
        double targetDegrees,
        SolarTrackingConfiguration configuration,
        CancellationToken cancellationToken);
}
