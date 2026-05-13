using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Application.UseCases;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Tests.Application.UseCases;

public sealed class ApplySteeringUseCaseUnitTests
{
    [Theory]
    [InlineData(SteeringDirection.Up)]
    [InlineData(SteeringDirection.Down)]
    public async Task ExecuteAsync_DelegatesToActuatorWithDirectionAndPins(SteeringDirection direction)
    {
        Mock<ILinearMotorActuator> actuator = new(MockBehavior.Strict);
        LinearMotorPinPair pins = new(moveUpPin: 17, moveDownPin: 27);
        actuator
            .Setup(a => a.DriveAsync(pins, direction, It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);

        ApplySteeringUseCase useCase = new(actuator.Object, NullLogger<ApplySteeringUseCase>.Instance);

        await useCase.ExecuteAsync(pins, direction, CancellationToken.None);

        actuator.Verify(
            a => a.DriveAsync(pins, direction, It.IsAny<CancellationToken>()),
            Times.Once);
        actuator.VerifyNoOtherCalls();
    }
}
