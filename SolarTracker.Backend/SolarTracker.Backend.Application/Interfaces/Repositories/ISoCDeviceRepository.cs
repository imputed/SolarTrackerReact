using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Interfaces.Repositories;

public interface ISoCDeviceRepository
{
    ValueTask AddAsync(SoCDevice entity, CancellationToken cancellationToken);

    ValueTask ReissueTokenAsync(int id, string name, string tokenHash, CancellationToken cancellationToken);

    ValueTask DeleteAsync(int id, CancellationToken cancellationToken);

    ValueTask<SoCDevice?> FindByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

    ValueTask TouchLastSeenAsync(int id, DateTimeOffset timestamp, CancellationToken cancellationToken);
}
