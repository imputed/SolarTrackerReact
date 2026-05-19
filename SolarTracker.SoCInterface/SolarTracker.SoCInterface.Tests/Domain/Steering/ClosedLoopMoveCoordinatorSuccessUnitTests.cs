using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Enums;
using static SolarTracker.SoCInterface.Tests.Domain.Steering.ClosedLoopMoveCoordinatorTestFakes;

namespace SolarTracker.SoCInterface.Tests.Domain.Steering;

public sealed class ClosedLoopMoveCoordinatorSuccessUnitTests
{
    [Fact]
    public async Task MoveAsync_FirstReadingWithinThreshold_ReturnsSuccessWithoutDriving()
    {
        FakeTiltSensor sensor = new(new TiltMeasurement(10.2d, BaseTimestamp));
        FakeActuator actuator = new();
        FakeClock clock = new();
        IReadOnlyList<LinearMotor> motors = [new LinearMotor(30, new LinearMotorPinPair(11, 12))];

        ClosedLoopMoveResult result = await ClosedLoopMoveCoordinator.MoveAsync(
            tiltSensor: TiltSensor,
            motors: motors,
            targetDegrees: 10.0d,
            budget: new ClosedLoopMoveBudget(0.5d, new StepDuration(50), 5),
            sensor: sensor,
            actuator: actuator,
            clock: clock,
            cancellationToken: CancellationToken.None);

        Assert.Equal(ClosedLoopMoveOutcome.Success, result.Outcome);
        Assert.Equal(10.2d, result.FinalMeasurement?.Degrees);
        Assert.Equal(0, actuator.DriveCount);
        Assert.Equal(0, clock.WaitCount);
        Assert.Equal(1, sensor.ReadCount);
    }

    [Fact]
    public async Task MoveAsync_ReachesTargetInOneStep_DrivesUpThenStops()
    {
        FakeTiltSensor sensor = new(
            new TiltMeasurement(0d, BaseTimestamp),
            new TiltMeasurement(45d, BaseTimestamp.AddSeconds(1)));
        FakeActuator actuator = new();
        FakeClock clock = new();
        IReadOnlyList<LinearMotor> motors = [new LinearMotor(30, new LinearMotorPinPair(11, 12))];

        ClosedLoopMoveResult result = await ClosedLoopMoveCoordinator.MoveAsync(
            tiltSensor: TiltSensor,
            motors: motors,
            targetDegrees: 45d,
            budget: new ClosedLoopMoveBudget(0.5d, new StepDuration(50), 5),
            sensor: sensor,
            actuator: actuator,
            clock: clock,
            cancellationToken: CancellationToken.None);

        Assert.Equal(ClosedLoopMoveOutcome.Success, result.Outcome);
        Assert.Equal(45d, result.FinalMeasurement?.Degrees);
        Assert.Equal(1, actuator.DriveCount);
        Assert.Equal(SteeringDirection.Up, actuator.LastDriveDirection);
        Assert.Equal(1, actuator.StopCount);
        Assert.Equal(1, clock.WaitCount);
    }
}
