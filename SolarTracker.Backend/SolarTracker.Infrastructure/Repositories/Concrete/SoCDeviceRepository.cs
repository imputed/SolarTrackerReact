using Microsoft.EntityFrameworkCore;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.Infrastructure.Persistence.Mapping;

namespace SolarTracker.Infrastructure.Repositories.Concrete;

public sealed class SoCDeviceRepository(SolarTrackerDbContext dbContext) : ISoCDeviceRepository
{
    public async ValueTask AddAsync(SoCDevice entity, CancellationToken cancellationToken)
    {
        var row = SoCDevicePersistenceMapping.ToDb(entity);
        await dbContext.SoCDevices.AddAsync(row, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        entity.Id = row.Id;
    }

    public async ValueTask DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var row = await dbContext.SoCDevices.FindAsync([id], cancellationToken);
        if (row is not null)
        {
            dbContext.SoCDevices.Remove(row);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async ValueTask<SoCDevice?> FindByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrEmpty(tokenHash);

        var row = await dbContext.SoCDevices
            .AsNoTracking()
            .FirstOrDefaultAsync(
                device => device.TokenHash == tokenHash && device.IsActive,
                cancellationToken);

        return row is null ? null : SoCDevicePersistenceMapping.ToDomain(row);
    }

    public async ValueTask TouchLastSeenAsync(int id, DateTimeOffset timestamp, CancellationToken cancellationToken)
    {
        await dbContext.SoCDevices
            .Where(device => device.Id == id)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(device => device.LastSeenAt, timestamp),
                cancellationToken);
    }
}
