using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Enums;
using static SolarTracker.SoCInterface.Tests.Domain.Steering.ClosedLoopMoveCoordinatorTestFakes;

namespace SolarTracker.SoCInterface.Tests.Domain.Steering;

public sealed class ClosedLoopMoveCoordinatorThresholdUnitTests
{
    [Fact]
    public async Task MoveAsync_ExhaustsBudget_ReturnsThresholdNotMet()
    {
        FakeTiltSensor sensor = new(
            new TiltMeasurement(0d, BaseTimestamp),
            new TiltMeasurement(10d, BaseTimestamp.AddSeconds(1)));
        FakeActuator actuator = new();
        FakeClock clock = new();
        IReadOnlyList<LinearMotor> motors = [new LinearMotor(30, new LinearMotorPinPair(11, 12))];

        ClosedLoopMoveResult result = await ClosedLoopMoveCoordinator.MoveAsync(
            tiltSensor: TiltSensor,
            motors: motors,
            targetDegrees: 45d,
            budget: new ClosedLoopMoveBudget(0.5d, new StepDuration(50), 1),
            sensor: sensor,
            actuator: actuator,
            clock: clock,
            cancellationToken: CancellationToken.None);

        Assert.Equal(ClosedLoopMoveOutcome.ThresholdNotMet, result.Outcome);
        Assert.Equal(10d, result.FinalMeasurement?.Degrees);
        Assert.Equal(1, actuator.DriveCount);
    }
}
