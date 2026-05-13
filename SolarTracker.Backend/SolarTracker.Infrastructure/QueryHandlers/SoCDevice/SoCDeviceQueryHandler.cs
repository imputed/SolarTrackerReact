using Microsoft.EntityFrameworkCore;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.Infrastructure.Persistence.Entities;
using SolarTracker.Infrastructure.Persistence.Mapping;
using SoCDeviceEntity = SolarTracker.Domain.Entities.SoCDevice;

namespace SolarTracker.Infrastructure.QueryHandlers.SoCDevice;

public sealed class SoCDeviceQueryHandler(SolarTrackerDbContext dbContext) : ISoCDeviceQueryHandler
{
    public async ValueTask<SoCDeviceEntity?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        SoCDeviceDb? row = await dbContext.SoCDevices
            .AsNoTracking()
            .FirstOrDefaultAsync(device => device.Id == id, cancellationToken);

        return row?.ToDomain();
    }

    public async ValueTask<IReadOnlyList<SoCDeviceEntity>> ListAsync(CancellationToken cancellationToken)
    {
        List<SoCDeviceDb> rows = await dbContext.SoCDevices
            .AsNoTracking()
            .OrderBy(device => device.InstallationSiteId)
            .ToListAsync(cancellationToken);

        if (rows.Count == 0)
            return [];

        List<SoCDeviceEntity> entities = new(rows.Count);
        foreach (SoCDeviceDb row in rows)
            entities.Add(row.ToDomain());

        return entities;
    }

    public async ValueTask<SoCDeviceEntity?> FindByInstallationSiteIdAsync(
        int installationSiteId,
        CancellationToken cancellationToken)
    {
        SoCDeviceDb? row = await dbContext.SoCDevices
            .AsNoTracking()
            .FirstOrDefaultAsync(device => device.InstallationSiteId == installationSiteId, cancellationToken);

        return row?.ToDomain();
    }
}
