using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Infrastructure.Persistence.Mapping;

internal static class PanelInstrumentationCaptureScheduleConfigurationPersistenceMapping
{
    internal static PanelInstrumentationCaptureScheduleConfiguration ToDomain(
        this PanelInstrumentationCaptureScheduleConfigurationDb row) =>
        new()
        {
            Id = row.Id,
            IntervalMinutes = row.IntervalMinutes,
        };

    internal static PanelInstrumentationCaptureScheduleConfigurationDb ToDb(
        this PanelInstrumentationCaptureScheduleConfiguration entity) =>
        new()
        {
            Id = entity.Id,
            IntervalMinutes = entity.IntervalMinutes,
        };

    internal static void CopyScalarsFrom(
        this PanelInstrumentationCaptureScheduleConfigurationDb row,
        PanelInstrumentationCaptureScheduleConfiguration entity) =>
        row.IntervalMinutes = entity.IntervalMinutes;
}
