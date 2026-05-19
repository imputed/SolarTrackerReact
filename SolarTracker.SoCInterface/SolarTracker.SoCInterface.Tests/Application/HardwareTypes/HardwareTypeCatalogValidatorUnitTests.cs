using Microsoft.Extensions.Options;
using Moq;
using SolarTracker.SoCInterface.Application.HardwareTypes;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCContracts.HardwareTypes;

namespace SolarTracker.SoCInterface.Tests.Application.HardwareTypes;

public sealed class HardwareTypeCatalogValidatorUnitTests
{
    [Fact]
    public async Task ValidateAsync_Completes_WhenAllConfiguredTypesExistInBackendCatalog()
    {
        Mock<IHardwareTypeCatalogClient> client = new();
        client
            .Setup(c => c.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(BuildCatalog());

        HardwareTypeCatalogValidator sut = new(client.Object, Options.Create(BuildOptions()));

        await sut.ValidateAsync(CancellationToken.None);
    }

    [Fact]
    public async Task ValidateAsync_ThrowsMissingHardwareTypeException_WhenConfiguredTypeDoesNotExistInBackendCatalog()
    {
        SoCInterfaceClientOptions options = BuildOptions();
        options.PinSets[0].TiltSensor.Type = "UNKNOWN";

        Mock<IHardwareTypeCatalogClient> client = new();
        client
            .Setup(c => c.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(BuildCatalog());

        HardwareTypeCatalogValidator sut = new(client.Object, Options.Create(options));

        HardwareTypeCatalogValidationException ex =
            await Assert.ThrowsAsync<HardwareTypeCatalogValidationException>(() => sut.ValidateAsync(CancellationToken.None).AsTask());

        Assert.Equal(["UNKNOWN"], ex.MissingHardwareTypeKeys);
    }

    private static IReadOnlyList<SoCHardwareTypeDto> BuildCatalog() =>
    [
        new("MPU6050", "MPU-6050", "TiltSensor", "Tilt sensor"),
        new("INA219", "INA219", "CurrentSensor", "Current sensor"),
        new("TCA9548A", "TCA9548A", "I2cMultiplexer", "I2C multiplexer"),
        new("L298N", "L298N", "MotorDriver", "Motor driver"),
    ];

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
                LinearMotors = [new LinearMotorPinOptions { Type = "L298N", MoveUpPin = 17, MoveDownPin = 27 }],
            },
        ],
    };
}
