using Microsoft.EntityFrameworkCore;
using SolarTracker.Application.Analysis.SolarPanel;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Infrastructure.Analysis.SolarPanel;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.Infrastructure.Persistence.Entities;
using SolarTracker.Infrastructure.Persistence.Mapping;
using SolarPanelEntity = SolarTracker.Domain.Entities.SolarPanel;

namespace SolarTracker.Infrastructure.QueryHandlers.SolarPanel;

public sealed class SolarPanelQueryHandler(SolarTrackerDbContext dbContext) : ISolarPanelQueryHandler
{
    public async ValueTask<SolarPanelEntity?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var row = await dbContext.SolarPanels
            .AsNoTracking()
            .Include(panel => panel.InstallationSite)
            .Include(panel => panel.TiltMeasuringUnit)
            .Include(panel => panel.CurrentMeasuringUnit)
            .Include(panel => panel.LinearMotors)
            .AsSplitQuery()
            .FirstOrDefaultAsync(panel => panel.Id == id, cancellationToken);

        return row?.ToDomain(loadChildren: true);
    }

    public async ValueTask<IReadOnlyList<SolarPanelEntity>> AnalyzeAsync(
        SolarPanelAnalyzeRequest request,
        CancellationToken cancellationToken)
    {
        var queryable = dbContext.SolarPanels
            .AsNoTracking()
            .Include(panel => panel.TiltMeasuringUnit)
            .Include(panel => panel.CurrentMeasuringUnit)
            .Include(panel => panel.LinearMotors)
            .AsSplitQuery();
        queryable = queryable.ApplyAnalyze(request);

        List<SolarPanelDb> rows = await queryable.ToListAsync(cancellationToken);
        if (rows.Count == 0)
            return [];

        List<SolarPanelEntity> entities = new(rows.Count);
        foreach (var row in rows)
        {
            entities.Add(row.ToDomain(loadChildren: true));
        }

        return entities;
    }

    public async ValueTask<IReadOnlyList<int>> ListSolarPanelIdsWithTiltAndCurrentAsync(CancellationToken cancellationToken)
    {
        List<int> ids = await dbContext.SolarPanels
            .AsNoTracking()
            .Where(panel => panel.TiltMeasuringUnit != null && panel.CurrentMeasuringUnit != null)
            .OrderBy(panel => panel.Id)
            .Select(panel => panel.Id)
            .ToListAsync(cancellationToken);

        return ids;
    }
}
