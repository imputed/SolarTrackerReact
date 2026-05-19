using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Presentation.Configuration;

namespace SolarTracker.SoCInterface.Tests.Presentation.Configuration;

public sealed class SoCInterfaceClientOptionsValidatorUnitTests
{
    [Fact]
    public void Validate_ReturnsSuccess_ForCompleteI2cPinSetConfiguration()
    {
        SoCInterfaceClientOptionsValidator sut = new();

        ValidateOptionsResult result = sut.Validate(null, BuildOptions());

        Assert.False(result.Failed);
    }

    [Fact]
    public void Validate_ReturnsFailure_ForInvalidI2cValues()
    {
        SoCInterfaceClientOptions options = BuildOptions();
        options.I2c.BusId = -1;
        options.I2c.Multiplexer.Address = 128;
        options.PinSets[0].TiltSensor.MultiplexerChannel = 8;
        options.PinSets[0].CurrentSensor.DeviceAddress = 128;

        SoCInterfaceClientOptionsValidator sut = new();

        ValidateOptionsResult result = sut.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains(result.Failures, failure => failure.Contains("I2C bus id", StringComparison.Ordinal));
        Assert.Contains(result.Failures, failure => failure.Contains("TCA9548A I2C address", StringComparison.Ordinal));
        Assert.Contains(result.Failures, failure => failure.Contains("multiplexer channel", StringComparison.Ordinal));
        Assert.Contains(result.Failures, failure => failure.Contains("CurrentSensor I2C address", StringComparison.Ordinal));
    }

    private static SoCInterfaceClientOptions BuildOptions() => new()
    {
        HardwareConfigurationGuid = Guid.Parse("11111111-1111-1111-1111-111111111111"),
        I2c = new I2cBusOptions
        {
            BusId = 1,
            Multiplexer = new I2cMultiplexerOptions { Type = "TCA9548A", Address = 112 },
        },
        PinSets =
        [
            new GpioPinSetOptions
            {
                SolarModuleGuid = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                TiltSensor = new I2cSensorOptions { Type = "MPU6050", MultiplexerChannel = 0, DeviceAddress = 104 },
                CurrentSensor = new I2cSensorOptions { Type = "INA219", MultiplexerChannel = 1, DeviceAddress = 64 },
                LinearMotors = [new LinearMotorPinOptions { MoveUpPin = 17, MoveDownPin = 27 }],
            },
        ],
    };
}
