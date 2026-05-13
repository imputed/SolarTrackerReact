using Microsoft.EntityFrameworkCore;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.Infrastructure.Persistence.Entities;
using SolarTracker.Infrastructure.Persistence.Mapping;

namespace SolarTracker.Infrastructure.Repositories.Concrete;

public sealed class PanelInstrumentationCaptureScheduleConfigurationRepository(SolarTrackerDbContext dbContext)
    : IPanelInstrumentationCaptureScheduleConfigurationRepository
{
    public async ValueTask<PanelInstrumentationCaptureScheduleConfiguration> GetAsync(CancellationToken cancellationToken)
    {
        var row = await dbContext.PanelInstrumentationCaptureScheduleConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == PanelInstrumentationCaptureScheduleConfiguration.SingletonId,
                cancellationToken);

        return row is null
            ? PanelInstrumentationCaptureScheduleConfiguration.CreateDefault()
            : row.ToDomain();
    }

    public async ValueTask<PanelInstrumentationCaptureScheduleConfiguration> UpsertAsync(
        PanelInstrumentationCaptureScheduleConfiguration entity,
        CancellationToken cancellationToken)
    {
        var row = await dbContext.PanelInstrumentationCaptureScheduleConfigurations
            .FirstOrDefaultAsync(
                x => x.Id == PanelInstrumentationCaptureScheduleConfiguration.SingletonId,
                cancellationToken);

        if (row is null)
        {
            row = entity.ToDb();
            await dbContext.PanelInstrumentationCaptureScheduleConfigurations.AddAsync(row, cancellationToken);
        }
        else
        {
            row.CopyScalarsFrom(entity);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return row.ToDomain();
    }
}
