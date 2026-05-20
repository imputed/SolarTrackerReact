using Moq;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.Errors;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Domain.Entities;

public sealed class SolarPanelGetPositionUnitTests
{
    private static readonly Guid SolarModuleGuid = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public async Task GetPosition_ShouldReturnTiltMeasurement_WhenTiltMeasuringUnitExists()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        TiltMeasuringUnit tiltMeasuringUnit = new() { Id = 3, SolarPanelId = 10 };
        SolarPanel solarPanel = new()
        {
            Id = 10,
            InstallationSiteId = 4,
            SolarModuleGuid = SolarModuleGuid,
            TiltMeasuringUnit = tiltMeasuringUnit,
        };
        TiltMeasurement expected = new(12.5d, new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
        Mock<ITiltMeasuringUnitPositionReader> positionReader = new();
        positionReader.Setup(x => x.GetCurrentPositionAsync(tiltMeasuringUnit, 4, SolarModuleGuid, cancellationToken))
            .Returns(ValueTask.FromResult(expected));

        TiltMeasurement result = await solarPanel.GetPosition(positionReader.Object, cancellationToken);

        Assert.Equal(expected, result);
        positionReader.Verify(
            x => x.GetCurrentPositionAsync(tiltMeasuringUnit, 4, SolarModuleGuid, cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task GetPosition_ShouldThrow_WhenTiltMeasuringUnitDoesNotExist()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        SolarPanel solarPanel = new()
        {
            Id = 10,
            InstallationSiteId = 4,
            TiltMeasuringUnit = null,
        };
        Mock<ITiltMeasuringUnitPositionReader> positionReader = new();

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => solarPanel.GetPosition(positionReader.Object, cancellationToken).AsTask());

        Assert.Equal(DomainTextCatalog.SolarPanel.PositionRequiresTiltMeasuringUnit(), exception.Message);
    }
}
