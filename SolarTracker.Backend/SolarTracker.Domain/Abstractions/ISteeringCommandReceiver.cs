namespace SolarTracker.Domain.Abstractions;

public interface ISteeringCommandReceiver
{
    ValueTask MoveUpAsync(int installationSiteId, int moveUpPin, int moveDownPin, CancellationToken cancellationToken);

    ValueTask MoveDownAsync(int installationSiteId, int moveUpPin, int moveDownPin, CancellationToken cancellationToken);

    ValueTask StopAsync(int installationSiteId, int moveUpPin, int moveDownPin, CancellationToken cancellationToken);
}
