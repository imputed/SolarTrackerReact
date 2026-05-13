namespace SolarTracker.Infrastructure.Persistence.Entities;

public sealed class SoCDeviceDb
{
    public int Id { get; set; }

    public int InstallationSiteId { get; set; }

    public required string Name { get; set; }

    public required string TokenHash { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? LastSeenAt { get; set; }

    public bool IsActive { get; set; }

    public InstallationSiteDb? InstallationSite { get; set; }
}
