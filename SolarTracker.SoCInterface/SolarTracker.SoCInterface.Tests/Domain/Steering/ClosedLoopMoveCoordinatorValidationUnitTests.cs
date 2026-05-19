using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;
using static SolarTracker.SoCInterface.Tests.Domain.Steering.ClosedLoopMoveCoordinatorTestFakes;

namespace SolarTracker.SoCInterface.Tests.Domain.Steering;

public sealed class ClosedLoopMoveCoordinatorValidationUnitTests
{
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
}
