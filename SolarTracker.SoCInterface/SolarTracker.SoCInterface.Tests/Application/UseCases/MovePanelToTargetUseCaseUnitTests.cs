using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.SoCInterface.Application.UseCases;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Tests.Application.UseCases;

public sealed class MovePanelToTargetUseCaseUnitTests
{
    [Fact]
    public async Task ExecuteAsync_DispatchesToCoordinatorAndReturnsSuccessResponse_WhenInitialReadingMatchesTarget()
    {
        DateTime sampledAt = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);
        TiltMeasurement measurement = new(45d, sampledAt);

        Mock<ITiltSensor> sensor = new(MockBehavior.Strict);
        Mock<ILinearMotorActuator> actuator = new(MockBehavior.Strict);
        Mock<IStepClock> clock = new(MockBehavior.Strict);

        sensor.Setup(s => s.ReadAsync(It.IsAny<GpioPin>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(measurement);

        MovePanelToTargetUseCase useCase = new(
            sensor.Object,
            actuator.Object,
            clock.Object,
            NullLogger<MovePanelToTargetUseCase>.Instance);

        MovePanelToTargetRequest request = new(
            TargetDegrees: 45d,
            ThresholdDegrees: 0.5d,
            StepDurationMs: 250,
            MaxAdjustmentSteps: 5,
            TiltSensorGpioPin: 17,
            Motors: [new MotorPinAssignment(30, 11, 12)]);

        MovePanelToTargetResponse response = await useCase.ExecuteAsync(request, CancellationToken.None);

        Assert.Equal(PanelMoveOutcome.Success, response.Outcome);
        Assert.Equal(45d, response.FinalDegrees);
        Assert.Equal(sampledAt, response.FinalTimestampUtc);
        actuator.VerifyNoOtherCalls();
        clock.VerifyNoOtherCalls();
    }
}
