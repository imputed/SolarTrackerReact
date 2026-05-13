using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Domain.Entities;

public sealed class SolarPanelMovementValidationUnitTests
{
    [Fact]
    public void ValidateSolarPanelForMovement_ShouldReturnTiltMeasuringUnitMissing_WhenTiltMeasuringUnitDoesNotExist()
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
    public void ValidateSolarPanelForMovement_ShouldReturnLinearMotorsMissing_WhenLinearMotorsDoNotExist()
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

    [Fact]
    public void ValidateSolarPanelForMovement_ShouldReturnValid_WhenTiltMeasuringUnitAndLinearMotorsExist()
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
}
