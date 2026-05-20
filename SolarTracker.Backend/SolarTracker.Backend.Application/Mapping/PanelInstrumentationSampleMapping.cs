using SolarTracker.Application.Dtos.PanelInstrumentationSample;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Mapping;

public static class PanelInstrumentationSampleMapping
{
    public static PanelInstrumentationSampleDto ToDto(this PanelInstrumentationSample entity) =>
        new(
            entity.Id,
            entity.SolarPanelId,
            entity.RecordedAtUtc,
            entity.TiltDegrees,
            entity.CurrentMilliamps);
}
