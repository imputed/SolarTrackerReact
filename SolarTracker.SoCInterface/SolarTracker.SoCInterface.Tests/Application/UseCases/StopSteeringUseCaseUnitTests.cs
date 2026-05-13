using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Application.UseCases;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Tests.Application.UseCases;

public sealed class StopSteeringUseCaseUnitTests
{
    [Fact]
    public async Task ExecuteAsync_DelegatesToActuatorStop()
    {
        Mock<ILinearMotorActuator> actuator = new(MockBehavior.Strict);
        LinearMotorPinPair pins = new(moveUpPin: 17, moveDownPin: 27);
        actuator
            .Setup(a => a.StopAsync(pins, It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);

        StopSteeringUseCase useCase = new(actuator.Object, NullLogger<StopSteeringUseCase>.Instance);

        await useCase.ExecuteAsync(pins, CancellationToken.None);

        actuator.Verify(
            a => a.StopAsync(pins, It.IsAny<CancellationToken>()),
            Times.Once);
        actuator.VerifyNoOtherCalls();
    }
}
