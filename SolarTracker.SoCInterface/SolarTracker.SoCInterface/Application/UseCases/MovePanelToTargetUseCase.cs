using Microsoft.Extensions.Logging;
using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.SoCInterface.Application.Logging;
using SolarTracker.SoCInterface.Application.Mapping;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Application.UseCases;

internal sealed class MovePanelToTargetUseCase(
    ITiltSensor sensor,
    ILinearMotorActuator actuator,
    IStepClock clock,
    ILogger<MovePanelToTargetUseCase> logger)
{
    internal async ValueTask<MovePanelToTargetResponse> ExecuteAsync(
        MovePanelToTargetRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        GpioPin tiltSensorPin = request.ToTiltPin();
        IReadOnlyList<LinearMotor> motors = request.ToMotors();
        ClosedLoopMoveBudget budget = request.ToBudget();

        ApplicationLog.MovePanelStarted(logger, request.TargetDegrees, motors.Count, budget.MaxSteps);

        ClosedLoopMoveResult result = await ClosedLoopMoveCoordinator
            .MoveAsync(tiltSensorPin, motors, request.TargetDegrees, budget, sensor, actuator, clock, cancellationToken)
            .ConfigureAwait(false);

        LogResult(result);
        return result.ToWire();
    }

    private void LogResult(ClosedLoopMoveResult result)
    {
        switch (result.Outcome)
        {
            case ClosedLoopMoveOutcome.Success:
                ApplicationLog.MovePanelSucceeded(logger, result.FinalMeasurement!.Value.Degrees);
                break;
            case ClosedLoopMoveOutcome.ThresholdNotMet:
                ApplicationLog.MovePanelThresholdNotMet(logger, result.FinalMeasurement!.Value.Degrees);
                break;
            case ClosedLoopMoveOutcome.MovementFailed:
            case ClosedLoopMoveOutcome.MovementStepReverted:
            case ClosedLoopMoveOutcome.MovementRecoveryFailed:
                ApplicationLog.MovePanelMotorFailed(
                    logger,
                    result.Outcome,
                    result.FailedMotorId ?? 0,
                    result.FailureMessage ?? string.Empty,
                    result.RecoveryFailureMessage ?? string.Empty);
                break;
        }
    }
}
