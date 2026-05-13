using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Interfaces.Repositories;

public interface IPanelInstrumentationSampleRepository
{
    ValueTask AddAsync(PanelInstrumentationSample entity, CancellationToken cancellationToken);
}
