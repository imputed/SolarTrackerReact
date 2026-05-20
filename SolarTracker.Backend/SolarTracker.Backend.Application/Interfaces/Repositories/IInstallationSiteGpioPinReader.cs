using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Application.Interfaces.Repositories;

public interface IInstallationSiteGpioPinReader
{

    ValueTask<InstallationSiteGpioPinSnapshot?> GetSnapshotForSolarPanelAsync(
        int solarPanelId,
        CancellationToken cancellationToken);
}
