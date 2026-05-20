using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Infrastructure.Persistence.Mapping;

internal static class PanelInstrumentationSamplePersistenceMapping
{
    internal static PanelInstrumentationSample ToDomain(this PanelInstrumentationSampleDb row) =>
        new()
        {
            Id = row.Id,
            SolarPanelId = row.SolarPanelId,
            RecordedAtUtc = row.RecordedAtUtc,
            TiltDegrees = row.TiltDegrees,
            CurrentMilliamps = row.CurrentMilliamps,
        };

    internal static PanelInstrumentationSampleDb ToDb(this PanelInstrumentationSample entity) =>
        new()
        {
            Id = entity.Id,
            SolarPanelId = entity.SolarPanelId,
            RecordedAtUtc = entity.RecordedAtUtc,
            TiltDegrees = entity.TiltDegrees,
            CurrentMilliamps = entity.CurrentMilliamps,
        };
}
