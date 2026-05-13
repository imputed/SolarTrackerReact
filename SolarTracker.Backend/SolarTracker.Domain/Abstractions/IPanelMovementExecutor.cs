using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Domain.Abstractions;

public interface IPanelMovementExecutor
{
    ValueTask<SolarPanelMoveResult> MoveToTargetAsync(SolarPanel panel, double targetDegrees, CancellationToken cancellationToken);
}
