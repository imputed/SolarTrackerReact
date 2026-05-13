using Microsoft.EntityFrameworkCore;
using SolarTracker.Application.Analysis.InstrumentationSamples;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Analysis.InstrumentationSamples;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.Infrastructure.Persistence.Entities;
using SolarTracker.Infrastructure.Persistence.Mapping;

namespace SolarTracker.Infrastructure.QueryHandlers.InstrumentationSampleQueries;

public sealed class PanelInstrumentationSampleQueryHandler(SolarTrackerDbContext dbContext)
    : IPanelInstrumentationSampleQueryHandler
{
    public async ValueTask<IReadOnlyList<PanelInstrumentationSample>> AnalyzeAsync(
        InstrumentationSampleAnalyzeRequest request,
        CancellationToken cancellationToken)
    {
        IQueryable<PanelInstrumentationSampleDb> queryable = dbContext.PanelInstrumentationSamples.AsNoTracking();
        queryable = queryable.ApplyAnalyze(request);

        List<PanelInstrumentationSampleDb> rows = await queryable.ToListAsync(cancellationToken);
        if (rows.Count == 0)
            return [];

        List<PanelInstrumentationSample> entities = new(rows.Count);
        foreach (PanelInstrumentationSampleDb row in rows)
            entities.Add(row.ToDomain());

        return entities;
    }
}
