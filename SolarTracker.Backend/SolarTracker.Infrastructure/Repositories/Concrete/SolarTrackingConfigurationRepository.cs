using Microsoft.EntityFrameworkCore;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.Infrastructure.Persistence.Mapping;

namespace SolarTracker.Infrastructure.Repositories.Concrete;

public sealed class SolarTrackingConfigurationRepository(
    SolarTrackerDbContext dbContext) : ISolarTrackingConfigurationRepository
{
    public async ValueTask<SolarTrackingConfiguration> GetBySolarPanelIdAsync(
        int solarPanelId,
        CancellationToken cancellationToken)
    {
        var row = await dbContext.SolarTrackingConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SolarPanelId == solarPanelId, cancellationToken);

        return row is null
            ? SolarTrackingConfiguration.CreateDefault(solarPanelId)
            : row.ToDomain();
    }

    public async ValueTask<SolarTrackingConfiguration> UpsertAsync(
        SolarTrackingConfiguration entity,
        CancellationToken cancellationToken)
    {
        var row = await dbContext.SolarTrackingConfigurations
            .FirstOrDefaultAsync(x => x.SolarPanelId == entity.SolarPanelId, cancellationToken);
        if (row is null)
        {
            row = entity.ToDb();
            await dbContext.SolarTrackingConfigurations.AddAsync(row, cancellationToken);
        }
        else
        {
            row.CopyScalarsFrom(entity);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return row.ToDomain();
    }

    public async ValueTask<IReadOnlyList<int>> ListEnabledSolarPanelIdsAsync(CancellationToken cancellationToken)
    {
        List<int> ids = await dbContext.SolarTrackingConfigurations
            .AsNoTracking()
            .Where(x => x.Enabled)
            .OrderBy(x => x.SolarPanelId)
            .Select(x => x.SolarPanelId)
            .ToListAsync(cancellationToken);

        return ids;
    }
}
