using Microsoft.Extensions.Logging;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Infrastructure.Logging;

namespace SolarTracker.Infrastructure.Hardware;

/// <summary>
/// In-process fake of <see cref="ISteeringCommandReceiver"/> used when the
/// backend runs without a connected SoC (development, CI, smoke tests).
/// Logs the intended pin transitions and returns immediately.
/// </summary>
public sealed class FakeLinearMotorActuator(ILogger<FakeLinearMotorActuator> logger) : ISteeringCommandReceiver
{
    public ValueTask MoveUpAsync(int installationSiteId, int moveUpPin, int moveDownPin, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InfrastructureLog.SimulatingMoveUp(logger, installationSiteId, moveUpPin, moveDownPin);
        return ValueTask.CompletedTask;
    }

    public ValueTask MoveDownAsync(int installationSiteId, int moveUpPin, int moveDownPin, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InfrastructureLog.SimulatingMoveDown(logger, installationSiteId, moveUpPin, moveDownPin);
        return ValueTask.CompletedTask;
    }

    public ValueTask StopAsync(int installationSiteId, int moveUpPin, int moveDownPin, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InfrastructureLog.SimulatingStop(logger, installationSiteId, moveUpPin, moveDownPin);
        return ValueTask.CompletedTask;
    }
}
