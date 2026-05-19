using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Enums;

namespace SolarTracker.SoCInterface.Tests.Domain.Steering;

internal static class ClosedLoopMoveCoordinatorTestFakes
{
    internal static readonly DateTime BaseTimestamp = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);

    internal static readonly I2cSensorEndpoint TiltSensor = new("MPU6050", 0, 104);

    internal sealed class FakeTiltSensor : ITiltSensor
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

    internal sealed class FakeActuator : ILinearMotorActuator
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

    internal sealed class FakeClock : IStepClock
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
