using SolarTracker.Application.Dtos.SoCDevice;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Mapping;

public static class SoCDeviceMapping
{
    public static SoCDeviceDto ToDto(SoCDevice entity) =>
        new(
            entity.Id,
            entity.InstallationSiteId,
            entity.Name,
            entity.CreatedAt,
            entity.LastSeenAt,
            entity.IsActive);

    public static SoCDeviceIssuanceDto ToIssuance(SoCDevice entity, string plaintextToken) =>
        new(
            entity.Id,
            entity.InstallationSiteId,
            entity.Name,
            entity.CreatedAt,
            plaintextToken);
}
