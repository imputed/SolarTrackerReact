using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Infrastructure.Persistence.Mapping;

internal static class SoCDevicePersistenceMapping
{
    public static SoCDevice ToDomain(this SoCDeviceDb db) =>
        new()
        {
            Id = db.Id,
            InstallationSiteId = db.InstallationSiteId,
            Name = db.Name,
            TokenHash = db.TokenHash,
            CreatedAt = db.CreatedAt,
            LastSeenAt = db.LastSeenAt,
            IsActive = db.IsActive,
        };

    public static SoCDeviceDb ToDb(this SoCDevice domain) =>
        new()
        {
            Id = domain.Id,
            InstallationSiteId = domain.InstallationSiteId,
            Name = domain.Name,
            TokenHash = domain.TokenHash,
            CreatedAt = domain.CreatedAt,
            LastSeenAt = domain.LastSeenAt,
            IsActive = domain.IsActive,
        };
}
