using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Application.UseCases;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Presentation.Configuration;

namespace SolarTracker.SoCInterface.Tests.Application.UseCases;

public sealed class StopSteeringUseCaseUnitTests
{
    private static readonly Guid SolarModuleGuid = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public async Task ExecuteAsync_DelegatesToActuatorStop()
    {
        const int linearMotorId = 30;
        Mock<ILinearMotorActuator> actuator = new(MockBehavior.Strict);
        LinearMotorPinPair pins = new(moveUpPin: 17, moveDownPin: 27);
        actuator
            .Setup(a => a.StopAsync(pins, It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);

        StopSteeringUseCase useCase = new(
            actuator.Object,
            BuildPinSetProvider(),
            NullLogger<StopSteeringUseCase>.Instance);

        await useCase.ExecuteAsync(SolarModuleGuid, linearMotorId, CancellationToken.None);

        actuator.Verify(
            a => a.StopAsync(pins, It.IsAny<CancellationToken>()),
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
                    LinearMotors = [new LinearMotorPinOptions { LinearMotorId = 30, MoveUpPin = 17, MoveDownPin = 27 }],
                },
            ],
        };

        return new ConfiguredGpioPinSetProvider(Options.Create(options));
    }
}
