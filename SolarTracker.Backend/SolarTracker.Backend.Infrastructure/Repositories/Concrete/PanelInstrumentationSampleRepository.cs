using Microsoft.EntityFrameworkCore;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.Infrastructure.Persistence.Entities;
using SolarTracker.Infrastructure.Persistence.Mapping;

namespace SolarTracker.Infrastructure.Repositories.Concrete;

public sealed class PanelInstrumentationSampleRepository(SolarTrackerDbContext dbContext) : IPanelInstrumentationSampleRepository
{
    public async ValueTask AddAsync(PanelInstrumentationSample entity, CancellationToken cancellationToken)
    {
        var row = entity.ToDb();
        await dbContext.PanelInstrumentationSamples.AddAsync(row, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        entity.Id = row.Id;
    }
}
