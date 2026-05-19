using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Presentation.Configuration;

namespace SolarTracker.SoCInterface.Tests.Application.Configuration;

public sealed class ConfiguredGpioPinSetProviderUnitTests
{
    private static readonly Guid SolarModuleGuid = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public void GetRequired_ReturnsSensorEndpointsAndMotorPinsForSolarPanel()
    {
        ConfiguredGpioPinSetProvider sut = new(Options.Create(BuildOptions()));

        ConfiguredGpioPinSet pinSet = sut.GetRequired(SolarModuleGuid);

        Assert.Equal(SolarModuleGuid, pinSet.SolarModuleGuid);
        Assert.Equal(new I2cSensorEndpoint("MPU6050", 0, 104), pinSet.TiltSensor);
        Assert.Equal(new I2cSensorEndpoint("INA219", 1, 64), pinSet.CurrentSensor);
        Assert.Equal(new LinearMotorPinPair(17, 27), pinSet.MotorPinPairs[0]);
        Assert.Equal(1, pinSet.LinearMotors[0].Id);
    }

    [Fact]
    public void GetRequired_ReturnsGeneratedMotorIds()
    {
        ConfiguredGpioPinSetProvider sut = new(Options.Create(BuildOptions()));

        ConfiguredGpioPinSet pinSet = sut.GetRequired(SolarModuleGuid);

        Assert.Equal(1, pinSet.LinearMotors[0].Id);
        Assert.Equal(new LinearMotorPinPair(17, 27), pinSet.LinearMotors[0].Pins);
    }

    [Fact]
    public void ListPinSets_ReturnsConfiguredPinSetsOrderedByPanel()
    {
        ConfiguredGpioPinSetProvider sut = new(Options.Create(BuildOptions()));

        IReadOnlyList<ConfiguredGpioPinSet> pinSets = sut.ListPinSets();

        Assert.Single(pinSets);
        Assert.Equal(SolarModuleGuid, pinSets[0].SolarModuleGuid);
        Assert.Equal(new LinearMotorPinPair(17, 27), pinSets[0].MotorPinPairs[0]);
    }

    private static SoCInterfaceClientOptions BuildOptions() => new()
    {
        PinSets =
        [
            new GpioPinSetOptions
            {
                SolarModuleGuid = SolarModuleGuid,
                TiltSensor = new I2cSensorOptions { Type = "MPU6050", MultiplexerChannel = 0, DeviceAddress = 104 },
                CurrentSensor = new I2cSensorOptions { Type = "INA219", MultiplexerChannel = 1, DeviceAddress = 64 },
                LinearMotors = [new LinearMotorPinOptions { MoveUpPin = 17, MoveDownPin = 27 }],
            },
        ],
    };
}
