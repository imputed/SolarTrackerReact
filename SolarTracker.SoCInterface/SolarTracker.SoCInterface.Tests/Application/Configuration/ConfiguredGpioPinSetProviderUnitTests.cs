using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Presentation.Configuration;

namespace SolarTracker.SoCInterface.Tests.Application.Configuration;

public sealed class ConfiguredGpioPinSetProviderUnitTests
{
    [Fact]
    public void GetRequired_ReturnsSensorEndpointsAndMotorPinsForSolarPanel()
    {
        ConfiguredGpioPinSetProvider sut = new(Options.Create(BuildOptions()));

        ConfiguredGpioPinSet pinSet = sut.GetRequired(1);

        Assert.Equal(1, pinSet.SolarPanelId);
        Assert.Equal(new I2cSensorEndpoint("MPU6050", 0, 104), pinSet.TiltSensor);
        Assert.Equal(new I2cSensorEndpoint("INA219", 1, 64), pinSet.CurrentSensor);
        Assert.Equal(new LinearMotorPinPair(17, 27), pinSet.MotorPinPairs[0]);
        Assert.Equal(30, pinSet.LinearMotors[0].Id);
    }

    [Fact]
    public void GetRequiredLinearMotor_ReturnsSelectedMotorPins()
    {
        ConfiguredGpioPinSetProvider sut = new(Options.Create(BuildOptions()));

        ConfiguredLinearMotorPinSet motor = sut.GetRequiredLinearMotor(1, 30);

        Assert.Equal(1, motor.SolarPanelId);
        Assert.Equal(30, motor.LinearMotorId);
        Assert.Equal(new LinearMotorPinPair(17, 27), motor.Pins);
    }

    [Fact]
    public void ListLinearMotors_ReturnsConfiguredMotorsOrderedByPanelAndMotor()
    {
        ConfiguredGpioPinSetProvider sut = new(Options.Create(BuildOptions()));

        IReadOnlyList<ConfiguredLinearMotorPinSet> motors = sut.ListLinearMotors();

        Assert.Single(motors);
        Assert.Equal(1, motors[0].SolarPanelId);
        Assert.Equal(30, motors[0].LinearMotorId);
        Assert.Equal(new LinearMotorPinPair(17, 27), motors[0].Pins);
    }

    private static SoCInterfaceClientOptions BuildOptions() => new()
    {
        PinSets =
        [
            new GpioPinSetOptions
            {
                SolarPanelId = 1,
                TiltSensor = new I2cSensorOptions { Type = "MPU6050", MultiplexerChannel = 0, DeviceAddress = 104 },
                CurrentSensor = new I2cSensorOptions { Type = "INA219", MultiplexerChannel = 1, DeviceAddress = 64 },
                LinearMotors = [new LinearMotorPinOptions { LinearMotorId = 30, MoveUpPin = 17, MoveDownPin = 27 }],
            },
        ],
    };
}
