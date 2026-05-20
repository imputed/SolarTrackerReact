using Microsoft.Extensions.Logging;
using SolarTracker.Application.Dtos.PanelInstrumentationCaptureScheduleConfiguration;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Logging;
using SolarTracker.Application.Mapping;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Services;

public sealed class PanelInstrumentationCaptureScheduleConfigurationService(
    IPanelInstrumentationCaptureScheduleConfigurationRepository repository,
    ILogger<PanelInstrumentationCaptureScheduleConfigurationService> logger)
    : IPanelInstrumentationCaptureScheduleConfigurationService
{
    public async ValueTask<PanelInstrumentationCaptureScheduleConfigurationDto> UpdateAsync(
        UpdatePanelInstrumentationCaptureScheduleConfigurationDto dto,
        CancellationToken cancellationToken)
    {
        PanelInstrumentationCaptureScheduleConfiguration entity = dto.ToDomain();
        PanelInstrumentationCaptureScheduleConfiguration updated =
            await repository.UpsertAsync(entity, cancellationToken);
        PanelInstrumentationCaptureScheduleConfigurationDto result = updated.ToDto();
        ApplicationLog.UpdatedPanelInstrumentationCaptureScheduleConfiguration(logger, result.IntervalMinutes);
        return result;
    }

    public async ValueTask<PanelInstrumentationCaptureScheduleConfigurationDto> GetAsync(CancellationToken cancellationToken)
    {
        PanelInstrumentationCaptureScheduleConfiguration entity = await repository.GetAsync(cancellationToken);
        PanelInstrumentationCaptureScheduleConfigurationDto dto = entity.ToDto();
        ApplicationLog.RetrievedPanelInstrumentationCaptureScheduleConfiguration(logger, dto.IntervalMinutes);
        return dto;
    }
}
