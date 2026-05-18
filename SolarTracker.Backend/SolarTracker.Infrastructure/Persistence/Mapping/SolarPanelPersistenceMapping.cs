using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Infrastructure.Persistence.Mapping;

internal static class SolarPanelPersistenceMapping
{
    public static SolarPanel ToDomain(this SolarPanelDb db, bool loadChildren) =>
        new()
        {
            Id = db.Id,
            InstallationSiteId = db.InstallationSiteId,
            SerialNumber = db.SerialNumber,
            SolarModuleGuid = db.SolarModuleGuid,
            HardwareConfigurationGuid = db.HardwareConfigurationGuid,
            SolarTrackingConfiguration = loadChildren && db.SolarTrackingConfiguration is not null
                ? db.SolarTrackingConfiguration.ToDomain()
                : null,
            TiltMeasuringUnit = loadChildren ? db.TiltMeasuringUnit?.ToDomain() : null,
            CurrentMeasuringUnit = loadChildren ? db.CurrentMeasuringUnit?.ToDomain() : null,
            LinearMotors = loadChildren && db.LinearMotors is not null
                ? db.LinearMotors.Select(static motor => motor.ToDomain()).ToList()
                : [],
        };

    public static SolarPanelDb ToDb(this SolarPanel domain) =>
        new()
        {
            Id = domain.Id,
            InstallationSiteId = domain.InstallationSiteId,
            SerialNumber = domain.SerialNumber,
            SolarModuleGuid = domain.SolarModuleGuid,
            HardwareConfigurationGuid = domain.HardwareConfigurationGuid,
        };

    public static void CopyScalarsFrom(this SolarPanelDb target, SolarPanel source)
    {
        target.InstallationSiteId = source.InstallationSiteId;
        target.SerialNumber = source.SerialNumber;
        if (source.SolarModuleGuid != Guid.Empty)
            target.SolarModuleGuid = source.SolarModuleGuid;
        if (source.HardwareConfigurationGuid != Guid.Empty)
            target.HardwareConfigurationGuid = source.HardwareConfigurationGuid;
    }
}
