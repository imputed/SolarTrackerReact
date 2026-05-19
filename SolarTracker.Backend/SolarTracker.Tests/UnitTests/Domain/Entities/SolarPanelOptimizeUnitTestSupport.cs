using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Domain.Entities;

internal static class SolarPanelOptimizeUnitTestSupport
{
    public static SolarPanel BuildOptimizablePanel(bool enabled) =>
        new()
        {
            Id = 10,
            InstallationSiteId = 4,
            InstallationSite = new InstallationSite
            {
                Id = 4,
                Name = "Primary site",
                Latitude = 50.1m,
                Longitude = 8.6m,
            },
            SolarTrackingConfiguration = new SolarTrackingConfiguration
            {
                SolarPanelId = 10,
                Enabled = enabled,
            },
            TiltMeasuringUnit = new TiltMeasuringUnit { Id = 3, SolarPanelId = 10 },
            LinearMotors = [new LinearMotor { Id = 30, SolarPanelId = 10, Ordinal = 1 }],
        };
}
