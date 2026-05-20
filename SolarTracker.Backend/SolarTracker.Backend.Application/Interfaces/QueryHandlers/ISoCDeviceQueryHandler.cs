using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Interfaces.QueryHandlers;

public interface ISoCDeviceQueryHandler
{
    ValueTask<SoCDevice?> GetByIdAsync(int id, CancellationToken cancellationToken);

    ValueTask<IReadOnlyList<SoCDevice>> ListAsync(CancellationToken cancellationToken);

    ValueTask<SoCDevice?> FindByInstallationSiteIdAsync(int installationSiteId, CancellationToken cancellationToken);
}
