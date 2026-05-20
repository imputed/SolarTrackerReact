namespace SolarTracker.Domain.Abstractions;

public interface ISteeringCommandReceiver
{
    ValueTask MoveUpAsync(
        int installationSiteId,
        int solarPanelId,
        Guid solarModuleGuid,
        CancellationToken cancellationToken);

    ValueTask MoveDownAsync(
        int installationSiteId,
        int solarPanelId,
        Guid solarModuleGuid,
        CancellationToken cancellationToken);

    ValueTask StopAsync(
        int installationSiteId,
        int solarPanelId,
        Guid solarModuleGuid,
        CancellationToken cancellationToken);
}
