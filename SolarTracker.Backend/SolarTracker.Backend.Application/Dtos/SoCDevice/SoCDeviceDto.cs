namespace SolarTracker.Application.Dtos.SoCDevice;

public sealed record SoCDeviceDto(
    int Id,
    int InstallationSiteId,
    string Name,
    DateTimeOffset CreatedAt,
    DateTimeOffset? LastSeenAt,
    bool IsActive,
    bool IsConnected);
