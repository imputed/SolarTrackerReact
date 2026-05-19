using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Enums;
using static SolarTracker.SoCInterface.Tests.Domain.Steering.ClosedLoopMoveCoordinatorTestFakes;

namespace SolarTracker.SoCInterface.Tests.Domain.Steering;

public sealed class ClosedLoopMoveCoordinatorFailureUnitTests
{
    [Fact]
    public async Task MoveAsync_FirstMotorFails_ReturnsMovementFailedWithoutRecovery()
    {
        FakeTiltSensor sensor = new(new TiltMeasurement(0d, BaseTimestamp));
        FakeActuator actuator = new()
        {
            FailDriveOnMoveUpPin = 11,
            FailDriveMessage = "motor 30 blocked",
        };
        FakeClock clock = new();
        IReadOnlyList<LinearMotor> motors =
        [
            new LinearMotor(30, new LinearMotorPinPair(11, 12)),
            new LinearMotor(31, new LinearMotorPinPair(13, 14)),
        ];

        ClosedLoopMoveResult result = await ClosedLoopMoveCoordinator.MoveAsync(
            tiltSensor: TiltSensor,
            motors: motors,
            targetDegrees: 45d,
            budget: new ClosedLoopMoveBudget(0.5d, new StepDuration(50), 5),
            sensor: sensor,
            actuator: actuator,
            clock: clock,
            cancellationToken: CancellationToken.None);

        Assert.Equal(ClosedLoopMoveOutcome.MovementFailed, result.Outcome);
        Assert.Equal(30, result.FailedMotorId);
        Assert.Equal("motor 30 blocked", result.FailureMessage);
        Assert.Equal(0d, result.FinalMeasurement?.Degrees);
    }

    [Fact]
    public async Task MoveAsync_LaterMotorFails_RevertsAndReturnsStepReverted()
    {
        FakeTiltSensor sensor = new(new TiltMeasurement(0d, BaseTimestamp));
        FakeActuator actuator = new()
        {
            FailDriveOnMoveUpPin = 13,
            FailDriveMessage = "motor 31 blocked",
        };
        FakeClock clock = new();
        IReadOnlyList<LinearMotor> motors =
        [
            new LinearMotor(30, new LinearMotorPinPair(11, 12)),
            new LinearMotor(31, new LinearMotorPinPair(13, 14)),
        ];

        ClosedLoopMoveResult result = await ClosedLoopMoveCoordinator.MoveAsync(
            tiltSensor: TiltSensor,
            motors: motors,
            targetDegrees: 45d,
            budget: new ClosedLoopMoveBudget(0.5d, new StepDuration(50), 5),
            sensor: sensor,
            actuator: actuator,
            clock: clock,
            cancellationToken: CancellationToken.None);

        Assert.Equal(ClosedLoopMoveOutcome.MovementStepReverted, result.Outcome);
        Assert.Equal(31, result.FailedMotorId);
        Assert.Equal("motor 31 blocked", result.FailureMessage);
        Assert.Equal(SteeringDirection.Down, actuator.LastDriveDirection);
        Assert.Equal(new LinearMotorPinPair(11, 12), actuator.LastDrivePins);
    }

    [Fact]
    public async Task MoveAsync_LaterMotorFailsAndRevertFails_ReturnsRecoveryFailed()
    {
        FakeTiltSensor sensor = new(new TiltMeasurement(0d, BaseTimestamp));
        FakeActuator actuator = new()
        {
            FailDriveOnMoveUpPin = 13,
            FailDriveMessage = "motor 31 blocked",
            FailRevertOnMoveUpPin = 11,
            FailRevertMessage = "revert blocked",
        };
        FakeClock clock = new();
        IReadOnlyList<LinearMotor> motors =
        [
            new LinearMotor(30, new LinearMotorPinPair(11, 12)),
            new LinearMotor(31, new LinearMotorPinPair(13, 14)),
        ];

        ClosedLoopMoveResult result = await ClosedLoopMoveCoordinator.MoveAsync(
            tiltSensor: TiltSensor,
            motors: motors,
            targetDegrees: 45d,
            budget: new ClosedLoopMoveBudget(0.5d, new StepDuration(50), 5),
            sensor: sensor,
            actuator: actuator,
            clock: clock,
            cancellationToken: CancellationToken.None);

        Assert.Equal(ClosedLoopMoveOutcome.MovementRecoveryFailed, result.Outcome);
        Assert.Equal(31, result.FailedMotorId);
        Assert.Equal("motor 31 blocked", result.FailureMessage);
        Assert.Equal("revert blocked", result.RecoveryFailureMessage);
    }
}
