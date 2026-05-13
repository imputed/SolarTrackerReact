using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Interfaces.Repositories;

public interface IPanelInstrumentationCaptureScheduleConfigurationRepository
{
    ValueTask<PanelInstrumentationCaptureScheduleConfiguration> GetAsync(CancellationToken cancellationToken);

    ValueTask<PanelInstrumentationCaptureScheduleConfiguration> UpsertAsync(
        PanelInstrumentationCaptureScheduleConfiguration entity,
        CancellationToken cancellationToken);
}
