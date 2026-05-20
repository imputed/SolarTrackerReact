namespace SolarTracker.Application.Interfaces.Realtime;

public interface ISoCInstallationSiteConnectionDisconnect
{
    ValueTask<int> TryDisconnectAsync(int installationSiteId, CancellationToken cancellationToken);
}
