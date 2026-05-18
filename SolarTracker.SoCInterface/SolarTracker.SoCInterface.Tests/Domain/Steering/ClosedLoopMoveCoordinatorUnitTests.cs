using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Tests.Domain.Steering;

public sealed class ClosedLoopMoveCoordinatorUnitTests
{
    private static readonly DateTime BaseTimestamp = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);
    private static readonly I2cSensorEndpoint TiltSensor = new("MPU6050", 0, 104);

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

    [Fact]
    public async Task MoveAsync_EmptyMotorList_Throws()
    {
        FakeTiltSensor sensor = new(new TiltMeasurement(0d, BaseTimestamp));
        await Assert.ThrowsAsync<ArgumentException>(() =>
            ClosedLoopMoveCoordinator.MoveAsync(
                tiltSensor: TiltSensor,
                motors: Array.Empty<LinearMotor>(),
                targetDegrees: 10d,
                budget: new ClosedLoopMoveBudget(0.5d, new StepDuration(50), 5),
                sensor: sensor,
                actuator: new FakeActuator(),
                clock: new FakeClock(),
                cancellationToken: CancellationToken.None).AsTask());
    }

    [Fact]
    public async Task MoveAsync_DuplicateMotorIds_Throws()
    {
        FakeTiltSensor sensor = new(new TiltMeasurement(0d, BaseTimestamp));
        LinearMotor[] motors =
        [
            new LinearMotor(30, new LinearMotorPinPair(11, 12)),
            new LinearMotor(30, new LinearMotorPinPair(13, 14)),
        ];

        await Assert.ThrowsAsync<ArgumentException>(() =>
            ClosedLoopMoveCoordinator.MoveAsync(
                tiltSensor: TiltSensor,
                motors: motors,
                targetDegrees: 45d,
                budget: new ClosedLoopMoveBudget(0.5d, new StepDuration(50), 5),
                sensor: sensor,
                actuator: new FakeActuator(),
                clock: new FakeClock(),
                cancellationToken: CancellationToken.None).AsTask());
    }

    private sealed class FakeTiltSensor : ITiltSensor
    {
        private readonly Queue<TiltMeasurement> readings;
        private readonly TiltMeasurement fallback;

        internal FakeTiltSensor(params TiltMeasurement[] readings)
        {
            this.readings = new Queue<TiltMeasurement>(readings);
            fallback = readings[^1];
        }

        internal int ReadCount { get; private set; }

        public ValueTask<TiltMeasurement> ReadAsync(I2cSensorEndpoint endpoint, CancellationToken cancellationToken)
        {
            ReadCount++;
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult(readings.Count > 0 ? readings.Dequeue() : fallback);
        }
    }

    private sealed class FakeActuator : ILinearMotorActuator
    {
        internal int DriveCount { get; private set; }

        internal int StopCount { get; private set; }

        internal SteeringDirection LastDriveDirection { get; private set; }

        internal LinearMotorPinPair LastDrivePins { get; private set; }

        internal int? FailDriveOnMoveUpPin { get; init; }

        internal string FailDriveMessage { get; init; } = "drive failed";

        internal int? FailRevertOnMoveUpPin { get; init; }

        internal string FailRevertMessage { get; init; } = "revert failed";

        public ValueTask DriveAsync(LinearMotorPinPair pins, SteeringDirection direction, CancellationToken cancellationToken)
        {
            DriveCount++;
            LastDriveDirection = direction;
            LastDrivePins = pins;
            cancellationToken.ThrowIfCancellationRequested();

            if (direction == SteeringDirection.Up && FailDriveOnMoveUpPin == pins.MoveUpPin)
                throw new InvalidOperationException(FailDriveMessage);

            if (direction == SteeringDirection.Down && FailRevertOnMoveUpPin == pins.MoveUpPin)
                throw new InvalidOperationException(FailRevertMessage);

            return ValueTask.CompletedTask;
        }

        public ValueTask StopAsync(LinearMotorPinPair pins, CancellationToken cancellationToken)
        {
            StopCount++;
            return ValueTask.CompletedTask;
        }
    }

    private sealed class FakeClock : IStepClock
    {
        internal int WaitCount { get; private set; }

        public ValueTask WaitForStepAsync(StepDuration duration, CancellationToken cancellationToken)
        {
            WaitCount++;
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.CompletedTask;
        }
    }
}
