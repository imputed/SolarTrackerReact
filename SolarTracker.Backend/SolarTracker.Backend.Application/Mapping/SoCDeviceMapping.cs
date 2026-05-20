using SolarTracker.Application.Dtos.SoCDevice;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Mapping;

public static class SoCDeviceMapping
{
    public static SoCDeviceDto ToDto(this SoCDevice entity, bool isConnected) =>
        new(
            entity.Id,
            entity.InstallationSiteId,
            entity.Name,
            entity.CreatedAt,
            entity.LastSeenAt,
            entity.IsActive,
            isConnected);
}
