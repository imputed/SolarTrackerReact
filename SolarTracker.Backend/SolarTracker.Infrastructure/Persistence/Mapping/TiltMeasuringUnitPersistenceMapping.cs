using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Infrastructure.Persistence.Mapping;

internal static class TiltMeasuringUnitPersistenceMapping
{
    public static TiltMeasuringUnit ToDomain(this TiltMeasuringUnitDb db) =>
        new()
        {
            Id = db.Id,
            SolarPanelId = db.SolarPanelId,
            Name = db.Name,
        };

    public static TiltMeasuringUnitDb ToDb(this TiltMeasuringUnit domain) =>
        new()
        {
            Id = domain.Id,
            SolarPanelId = domain.SolarPanelId,
            Name = domain.Name,
        };

    public static void CopyScalarsFrom(this TiltMeasuringUnitDb target, TiltMeasuringUnit source)
    {
        target.SolarPanelId = source.SolarPanelId;
        target.Name = source.Name;
    }
}
