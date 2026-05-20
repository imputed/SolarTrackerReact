using SolarTracker.Application.Dtos.InstallationSite;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Mapping;

public static class InstallationSiteMapping
{
    public static InstallationSiteDto ToDto(this InstallationSite entity) =>
        new(
            entity.Id,
            entity.Name,
            entity.Latitude,
            entity.Longitude,
            entity.SolarPanels.Select(static panel => panel.ToDto()).ToList());

    public static InstallationSite ToDomain(this CreateInstallationSiteDto dto) =>
        new()
        {
            Name = dto.Name,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            SolarPanels = [],
        };

    public static InstallationSite ToDomain(this UpdateInstallationSiteDto dto) =>
        new()
        {
            Id = dto.Id,
            Name = dto.Name,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            SolarPanels = [],
        };
}
