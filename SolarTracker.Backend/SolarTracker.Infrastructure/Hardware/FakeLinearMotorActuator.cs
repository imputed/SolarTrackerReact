using Microsoft.Extensions.Logging;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Infrastructure.Logging;

namespace SolarTracker.Infrastructure.Hardware;

public sealed class FakeLinearMotorActuator(ILogger<FakeLinearMotorActuator> logger) : ISteeringCommandReceiver
{
    public ValueTask MoveUpAsync(
        int installationSiteId,
        int solarPanelId,
        Guid solarModuleGuid,
        int linearMotorId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InfrastructureLog.SimulatingMoveUp(logger, installationSiteId, solarPanelId, linearMotorId);
        return ValueTask.CompletedTask;
    }

    public ValueTask MoveDownAsync(
        int installationSiteId,
        int solarPanelId,
        Guid solarModuleGuid,
        int linearMotorId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InfrastructureLog.SimulatingMoveDown(logger, installationSiteId, solarPanelId, linearMotorId);
        return ValueTask.CompletedTask;
    }

    public ValueTask StopAsync(
        int installationSiteId,
        int solarPanelId,
        Guid solarModuleGuid,
        int linearMotorId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InfrastructureLog.SimulatingStop(logger, installationSiteId, solarPanelId, linearMotorId);
        return ValueTask.CompletedTask;
    }
}
