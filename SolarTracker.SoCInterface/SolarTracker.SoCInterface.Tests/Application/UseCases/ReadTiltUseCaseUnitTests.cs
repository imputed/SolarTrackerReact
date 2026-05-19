using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Application.UseCases;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Presentation.Configuration;

namespace SolarTracker.SoCInterface.Tests.Application.UseCases;

public sealed class ReadTiltUseCaseUnitTests
{
    private static readonly Guid SolarModuleGuid = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public async Task ExecuteAsync_DelegatesToSensorAndReturnsMeasurement()
    {
        DateTime timestamp = new(2026, 5, 13, 10, 47, 0, DateTimeKind.Utc);
        TiltMeasurement expected = new(Degrees: 42.5d, TimestampUtc: timestamp);
        I2cSensorEndpoint endpoint = new("MPU6050", 0, 104);

        Mock<ITiltSensor> sensor = new(MockBehavior.Strict);
        sensor
            .Setup(s => s.ReadAsync(endpoint, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        ReadTiltUseCase useCase = new(
            sensor.Object,
            BuildPinSetProvider(),
            NullLogger<ReadTiltUseCase>.Instance);

        TiltMeasurement actual = await useCase.ExecuteAsync(SolarModuleGuid, CancellationToken.None);

        Assert.Equal(expected, actual);
        sensor.Verify(
            s => s.ReadAsync(endpoint, It.IsAny<CancellationToken>()),
            Times.Once);
        sensor.VerifyNoOtherCalls();
    }

    private static IGpioPinSetProvider BuildPinSetProvider()
    {
        SoCInterfaceClientOptions options = new()
        {
            PinSets =
            [
                new GpioPinSetOptions
                {
                    SolarModuleGuid = SolarModuleGuid,
                    TiltSensor = new I2cSensorOptions { Type = "MPU6050", MultiplexerChannel = 0, DeviceAddress = 104 },
                    CurrentSensor = new I2cSensorOptions { Type = "INA219", MultiplexerChannel = 1, DeviceAddress = 64 },
                    LinearMotors = [new LinearMotorPinOptions { MoveUpPin = 24, MoveDownPin = 25 }],
                },
            ],
        };

        return new ConfiguredGpioPinSetProvider(Options.Create(options));
    }
}
