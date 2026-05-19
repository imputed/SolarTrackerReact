using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Application.UseCases;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Presentation.Configuration;

namespace SolarTracker.SoCInterface.Tests.Application.UseCases;

public sealed class ApplySteeringUseCaseUnitTests
{
    private static readonly Guid SolarModuleGuid = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Theory]
    [InlineData(SteeringDirection.Up)]
    [InlineData(SteeringDirection.Down)]
    public async Task ExecuteAsync_DelegatesToActuatorForAllConfiguredMotors(SteeringDirection direction)
    {
        Mock<ILinearMotorActuator> actuator = new(MockBehavior.Strict);
        LinearMotorPinPair firstPins = new(moveUpPin: 17, moveDownPin: 27);
        LinearMotorPinPair secondPins = new(moveUpPin: 22, moveDownPin: 23);
        actuator
            .Setup(a => a.DriveAsync(firstPins, direction, It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);
        actuator
            .Setup(a => a.DriveAsync(secondPins, direction, It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);

        ApplySteeringUseCase useCase = new(
            actuator.Object,
            BuildPinSetProvider(),
            NullLogger<ApplySteeringUseCase>.Instance);

        await useCase.ExecuteAsync(SolarModuleGuid, direction, CancellationToken.None);

        actuator.Verify(
            a => a.DriveAsync(firstPins, direction, It.IsAny<CancellationToken>()),
            Times.Once);
        actuator.Verify(
            a => a.DriveAsync(secondPins, direction, It.IsAny<CancellationToken>()),
            Times.Once);
        actuator.VerifyNoOtherCalls();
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
                    LinearMotors =
                    [
                        new LinearMotorPinOptions { MoveUpPin = 17, MoveDownPin = 27 },
                        new LinearMotorPinOptions { MoveUpPin = 22, MoveDownPin = 23 },
                    ],
                },
            ],
        };

        return new ConfiguredGpioPinSetProvider(Options.Create(options));
    }
}
