using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Errors;
using SolarTracker.SoCInterface.Domain.Sensing;

namespace SolarTracker.SoCInterface.Domain.Steering;

/// <summary>
/// Stateless domain service that runs the closed-loop move algorithm on a SoC:
/// read tilt → compare to target → drive motors for one step → wait → stop →
/// re-read → repeat until within threshold or the iteration budget is exhausted.
/// The service uses the supplied ports for hardware I/O and timing; it owns no
/// state of its own and is safe to call concurrently with different inputs.
/// </summary>
public static class ClosedLoopMoveCoordinator
{
    public static async ValueTask<ClosedLoopMoveResult> MoveAsync(
        GpioPin tiltSensorPin,
        IReadOnlyList<LinearMotor> motors,
        double targetDegrees,
        ClosedLoopMoveBudget budget,
        ITiltSensor sensor,
        ILinearMotorActuator actuator,
        IStepClock clock,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(motors);
        ArgumentNullException.ThrowIfNull(sensor);
        ArgumentNullException.ThrowIfNull(actuator);
        ArgumentNullException.ThrowIfNull(clock);

        if (motors.Count == 0)
            throw new ArgumentException(DomainTextCatalog.PanelMotorsRequired, nameof(motors));

        IReadOnlyList<LinearMotor> orderedMotors = OrderById(motors);

        TiltMeasurement measurement = await sensor.ReadAsync(tiltSensorPin, cancellationToken).ConfigureAwait(false);

        for (int step = 0; step < budget.MaxSteps; step++)
        {
            double delta = targetDegrees - measurement.Degrees;
            if (Math.Abs(delta) <= budget.ThresholdDegrees)
                return ClosedLoopMoveResult.Success(measurement);

            SteeringDirection direction = delta > 0d ? SteeringDirection.Up : SteeringDirection.Down;

            ClosedLoopMoveResult? stepFailure = await ExecuteStepAsync(
                orderedMotors,
                direction,
                budget.StepDuration,
                actuator,
                clock,
                measurement,
                cancellationToken).ConfigureAwait(false);
            if (stepFailure is not null)
                return stepFailure;

            measurement = await sensor.ReadAsync(tiltSensorPin, cancellationToken).ConfigureAwait(false);
        }

        return ClosedLoopMoveResult.ThresholdNotMet(measurement);
    }

    private static async ValueTask<ClosedLoopMoveResult?> ExecuteStepAsync(
        IReadOnlyList<LinearMotor> orderedMotors,
        SteeringDirection direction,
        StepDuration stepDuration,
        ILinearMotorActuator actuator,
        IStepClock clock,
        TiltMeasurement lastMeasurement,
        CancellationToken cancellationToken)
    {
        List<LinearMotor> movedMotors = new(orderedMotors.Count);
        foreach (LinearMotor motor in orderedMotors)
        {
            string? failure = await DriveMotorAsync(motor, direction, stepDuration, actuator, clock, cancellationToken)
                .ConfigureAwait(false);
            if (failure is null)
            {
                movedMotors.Add(motor);
                continue;
            }

            return await HandleStepFailureAsync(
                movedMotors,
                direction,
                stepDuration,
                actuator,
                clock,
                motor.Id,
                failure,
                lastMeasurement,
                cancellationToken).ConfigureAwait(false);
        }

        return null;
    }

    private static async ValueTask<ClosedLoopMoveResult> HandleStepFailureAsync(
        IReadOnlyList<LinearMotor> movedMotors,
        SteeringDirection direction,
        StepDuration stepDuration,
        ILinearMotorActuator actuator,
        IStepClock clock,
        int failedMotorId,
        string failureMessage,
        TiltMeasurement lastMeasurement,
        CancellationToken cancellationToken)
    {
        if (movedMotors.Count == 0)
            return ClosedLoopMoveResult.MovementFailed(failedMotorId, failureMessage, lastMeasurement);

        SteeringDirection reverse = direction == SteeringDirection.Up ? SteeringDirection.Down : SteeringDirection.Up;
        string? recoveryFailure = await RevertMotorsAsync(movedMotors, reverse, stepDuration, actuator, clock, cancellationToken)
            .ConfigureAwait(false);
        if (recoveryFailure is null)
            return ClosedLoopMoveResult.MovementStepReverted(failedMotorId, failureMessage, lastMeasurement);

        return ClosedLoopMoveResult.MovementRecoveryFailed(failedMotorId, failureMessage, recoveryFailure, lastMeasurement);
    }

    private static async ValueTask<string?> RevertMotorsAsync(
        IReadOnlyList<LinearMotor> movedMotors,
        SteeringDirection reverseDirection,
        StepDuration stepDuration,
        ILinearMotorActuator actuator,
        IStepClock clock,
        CancellationToken cancellationToken)
    {
        for (int index = movedMotors.Count - 1; index >= 0; index--)
        {
            string? failure = await DriveMotorAsync(movedMotors[index], reverseDirection, stepDuration, actuator, clock, cancellationToken)
                .ConfigureAwait(false);
            if (failure is not null)
                return failure;
        }

        return null;
    }

    private static async ValueTask<string?> DriveMotorAsync(
        LinearMotor motor,
        SteeringDirection direction,
        StepDuration stepDuration,
        ILinearMotorActuator actuator,
        IStepClock clock,
        CancellationToken cancellationToken)
    {
        try
        {
            await actuator.DriveAsync(motor.Pins, direction, cancellationToken).ConfigureAwait(false);
            try
            {
                await clock.WaitForStepAsync(stepDuration, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                await actuator.StopAsync(motor.Pins, CancellationToken.None).ConfigureAwait(false);
            }

            return null;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return exception.Message;
        }
    }

    private static IReadOnlyList<LinearMotor> OrderById(IReadOnlyList<LinearMotor> motors)
    {
        LinearMotor[] copy = motors.ToArray();
        Array.Sort(copy, static (left, right) => left.Id.CompareTo(right.Id));
        for (int i = 1; i < copy.Length; i++)
        {
            if (copy[i].Id == copy[i - 1].Id)
                throw new ArgumentException(DomainTextCatalog.PanelMotorIdsMustBeUnique, nameof(motors));
        }
        return copy;
    }
}
