using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Infrastructure.Persistence.Mapping;

internal static class LinearMotorPersistenceMapping
{
    public static LinearMotor ToDomain(this LinearMotorDb db) =>
        new()
        {
            Id = db.Id,
            SolarPanelId = db.SolarPanelId,
            Name = db.Name,
            Ordinal = db.Ordinal,
        };

    public static LinearMotorDb ToDb(this LinearMotor domain) =>
        new()
        {
            Id = domain.Id,
            SolarPanelId = domain.SolarPanelId,
            Name = domain.Name,
            Ordinal = domain.Ordinal,
        };

    public static void CopyScalarsFrom(this LinearMotorDb target, LinearMotor source)
    {
        target.SolarPanelId = source.SolarPanelId;
        target.Name = source.Name;
        target.Ordinal = source.Ordinal;
    }
}
