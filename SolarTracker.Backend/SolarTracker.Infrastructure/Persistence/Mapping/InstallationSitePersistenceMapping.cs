using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Infrastructure.Persistence.Mapping;

internal static class InstallationSitePersistenceMapping
{
    public static InstallationSite ToDomain(this InstallationSiteDb db, bool loadChildren)
    {
        var panels = loadChildren && db.SolarPanels is not null
            ? db.SolarPanels.Select(static panel => panel.ToDomain(loadChildren: true)).ToList()
            : [];

        return new InstallationSite
        {
            Id = db.Id,
            Name = db.Name,
            Latitude = db.Latitude,
            Longitude = db.Longitude,
            SolarPanels = panels,
        };
    }

    public static InstallationSiteDb ToDb(this InstallationSite domain) =>
        new()
        {
            Id = domain.Id,
            Name = domain.Name,
            Latitude = domain.Latitude,
            Longitude = domain.Longitude,
        };

    public static void CopyScalarsFrom(this InstallationSiteDb target, InstallationSite source)
    {
        target.Name = source.Name;
        target.Latitude = source.Latitude;
        target.Longitude = source.Longitude;
    }
}
