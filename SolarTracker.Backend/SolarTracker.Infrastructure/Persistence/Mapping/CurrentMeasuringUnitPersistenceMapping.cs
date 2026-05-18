using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Infrastructure.Persistence.Mapping;

internal static class CurrentMeasuringUnitPersistenceMapping
{
    public static CurrentMeasuringUnit ToDomain(this CurrentMeasuringUnitDb db) =>
        new()
        {
            Id = db.Id,
            SolarPanelId = db.SolarPanelId,
            Name = db.Name,
        };

    public static CurrentMeasuringUnitDb ToDb(this CurrentMeasuringUnit domain) =>
        new()
        {
            Id = domain.Id,
            SolarPanelId = domain.SolarPanelId,
            Name = domain.Name,
        };

    public static void CopyScalarsFrom(this CurrentMeasuringUnitDb target, CurrentMeasuringUnit source)
    {
        target.SolarPanelId = source.SolarPanelId;
        target.Name = source.Name;
    }
}
