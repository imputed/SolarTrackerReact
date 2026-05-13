using Moq;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.Errors;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Domain.Entities;

public sealed class SolarPanelUnitTests
{
    [Fact]
    public async Task GetPosition_ShouldReturnTiltMeasurement_WhenTiltMeasuringUnitExists()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        TiltMeasuringUnit tiltMeasuringUnit = new() { Id = 3, SolarPanelId = 10, GpioPin = 17 };
        SolarPanel solarPanel = new()
        {
            Id = 10,
            InstallationSiteId = 4,
            TiltMeasuringUnit = tiltMeasuringUnit,
        };
        TiltMeasurement expected = new(12.5d, new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
        Mock<ITiltMeasuringUnitPositionReader> positionReader = new();
        positionReader.Setup(x => x.GetCurrentPositionAsync(tiltMeasuringUnit, 4, cancellationToken))
            .Returns(ValueTask.FromResult(expected));

        TiltMeasurement result = await solarPanel.GetPosition(positionReader.Object, cancellationToken);

        Assert.Equal(expected, result);
        positionReader.Verify(x => x.GetCurrentPositionAsync(tiltMeasuringUnit, 4, cancellationToken), Times.Once);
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

    [Fact]
    public void ValidateSolarPanelForMovement_ReturnsValid_WhenTiltUnitAndMotorsArePresent()
    {
        SolarPanel solarPanel = new()
        {
            Id = 10,
            InstallationSiteId = 4,
            TiltMeasuringUnit = new TiltMeasuringUnit { Id = 3, SolarPanelId = 10, GpioPin = 17 },
            LinearMotors = [new LinearMotor { Id = 20, SolarPanelId = 10, MoveUpGpioPin = 11, MoveDownGpioPin = 12 }],
        };

        SolarPanelMovementValidationResult result = solarPanel.ValidateSolarPanelForMovement();

        Assert.Equal(SolarPanelMovementValidationResult.Valid, result);
    }

    [Fact]
    public void ValidateSolarPanelForMovement_ReturnsTiltMeasuringUnitMissing_WhenTiltUnitIsNull()
    {
        SolarPanel solarPanel = new()
        {
            Id = 10,
            InstallationSiteId = 4,
            TiltMeasuringUnit = null,
            LinearMotors = [new LinearMotor { Id = 20, SolarPanelId = 10, MoveUpGpioPin = 11, MoveDownGpioPin = 12 }],
        };

        SolarPanelMovementValidationResult result = solarPanel.ValidateSolarPanelForMovement();

        Assert.Equal(SolarPanelMovementValidationResult.TiltMeasuringUnitMissing, result);
    }

    [Fact]
    public void ValidateSolarPanelForMovement_ReturnsLinearMotorsMissing_WhenNoMotorsPresent()
    {
        SolarPanel solarPanel = new()
        {
            Id = 10,
            InstallationSiteId = 4,
            TiltMeasuringUnit = new TiltMeasuringUnit { Id = 3, SolarPanelId = 10, GpioPin = 17 },
            LinearMotors = [],
        };

        SolarPanelMovementValidationResult result = solarPanel.ValidateSolarPanelForMovement();

        Assert.Equal(SolarPanelMovementValidationResult.LinearMotorsMissing, result);
    }
}
