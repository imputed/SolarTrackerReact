using SolarTracker.Application.Dtos.SolarPanel;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Mapping;

public static class SolarPanelMapping
{
    public static SolarPanelDto ToDto(this SolarPanel entity) =>
        new(
            entity.Id,
            entity.InstallationSiteId,
            entity.SerialNumber,
            entity.SolarModuleGuid,
            entity.HardwareConfigurationGuid,
            entity.TiltMeasuringUnit?.ToDto(),
            entity.CurrentMeasuringUnit?.ToDto(),
            entity.LinearMotors.Select(static motor => motor.ToDto()).ToList());

    public static SolarPanel ToDomain(this CreateSolarPanelDto dto) =>
        new()
        {
            InstallationSiteId = dto.InstallationSiteId,
            SerialNumber = dto.SerialNumber,
            SolarModuleGuid = Guid.Empty,
            HardwareConfigurationGuid = Guid.Empty,
            SolarTrackingConfiguration = null,
            TiltMeasuringUnit = null,
            CurrentMeasuringUnit = null,
            LinearMotors = [],
        };

    public static SolarPanel ToDomain(this UpdateSolarPanelDto dto) =>
        new()
        {
            Id = dto.Id,
            InstallationSiteId = dto.InstallationSiteId,
            SerialNumber = dto.SerialNumber,
            SolarModuleGuid = Guid.Empty,
            HardwareConfigurationGuid = Guid.Empty,
            SolarTrackingConfiguration = null,
            TiltMeasuringUnit = null,
            CurrentMeasuringUnit = null,
            LinearMotors = [],
        };
}
