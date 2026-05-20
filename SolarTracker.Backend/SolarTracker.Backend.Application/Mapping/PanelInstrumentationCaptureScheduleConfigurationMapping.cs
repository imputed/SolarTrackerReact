using SolarTracker.Application.Dtos.PanelInstrumentationCaptureScheduleConfiguration;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Mapping;

public static class PanelInstrumentationCaptureScheduleConfigurationMapping
{
    public static PanelInstrumentationCaptureScheduleConfigurationDto ToDto(
        this PanelInstrumentationCaptureScheduleConfiguration entity) =>
        new(entity.IntervalMinutes);

    public static PanelInstrumentationCaptureScheduleConfiguration ToDomain(
        this UpdatePanelInstrumentationCaptureScheduleConfigurationDto dto) =>
        new()
        {
            Id = PanelInstrumentationCaptureScheduleConfiguration.SingletonId,
            IntervalMinutes = dto.IntervalMinutes,
        };
}
