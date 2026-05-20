using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Services;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Application.Services;

internal sealed class SolarPanelServiceFixture
{
    public static SolarPanelService BuildService(
        ISolarPanelRepository repository,
        ISolarPanelQueryHandler? queryHandler = null,
        IPanelMovementExecutor? executor = null,
        ISolarOptimalPositionCalculator? calculator = null,
        TimeProvider? timeProvider = null) =>
        new(
            repository,
            queryHandler ?? Mock.Of<ISolarPanelQueryHandler>(),
            executor ?? Mock.Of<IPanelMovementExecutor>(),
            calculator ?? Mock.Of<ISolarOptimalPositionCalculator>(),
            timeProvider ?? TimeProvider.System,
            NullLogger<SolarPanelService>.Instance);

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

    public sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
