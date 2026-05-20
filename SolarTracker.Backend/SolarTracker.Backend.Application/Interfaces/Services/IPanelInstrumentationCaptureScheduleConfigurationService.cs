using SolarTracker.Application.Dtos.PanelInstrumentationCaptureScheduleConfiguration;

namespace SolarTracker.Application.Interfaces.Services;

public interface IPanelInstrumentationCaptureScheduleConfigurationService
{
    ValueTask<PanelInstrumentationCaptureScheduleConfigurationDto> UpdateAsync(
        UpdatePanelInstrumentationCaptureScheduleConfigurationDto dto,
        CancellationToken cancellationToken);

    ValueTask<PanelInstrumentationCaptureScheduleConfigurationDto> GetAsync(CancellationToken cancellationToken);
}
