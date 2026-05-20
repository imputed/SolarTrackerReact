using SolarTracker.Application.Dtos.PanelInstrumentation;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Application.Mapping;

public static class PanelInstrumentationReadResultMapping
{
    public static LivePanelInstrumentationDto ToDto(this PanelInstrumentationReadResult result, int solarPanelId) =>
        new(
            solarPanelId,
            result.IsComplete,
            result.TiltDegrees,
            result.CurrentMilliamps,
            result.TimestampUtc);
}
