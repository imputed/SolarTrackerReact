namespace SolarTracker.Domain.Abstractions;

public interface ISteeringCommandReceiver
{
    ValueTask MoveUpAsync(
        int installationSiteId,
        int solarPanelId,
        Guid solarModuleGuid,
        int linearMotorId,
        CancellationToken cancellationToken);

    ValueTask MoveDownAsync(
        int installationSiteId,
        int solarPanelId,
        Guid solarModuleGuid,
        int linearMotorId,
        CancellationToken cancellationToken);

    ValueTask StopAsync(
        int installationSiteId,
        int solarPanelId,
        Guid solarModuleGuid,
        int linearMotorId,
        CancellationToken cancellationToken);
}
