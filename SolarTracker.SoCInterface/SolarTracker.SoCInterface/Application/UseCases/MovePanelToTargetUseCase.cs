using Microsoft.Extensions.Logging;
using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.SoCInterface.Application.Logging;
using SolarTracker.SoCInterface.Application.Mapping;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Application.UseCases;

/// <summary>
/// Use case bound to the <see cref="SoCInterfaceHubMethods.Client.MovePanelToTarget"/>
/// hub method: unwraps the wire request, delegates the closed-loop iteration
/// to the domain service, and wraps the result back into the wire response.
/// </summary>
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

        GpioPin tiltSensorPin = MovePanelToTargetMapping.TiltPinFrom(request);
        IReadOnlyList<LinearMotor> motors = MovePanelToTargetMapping.MotorsFrom(request);
        ClosedLoopMoveBudget budget = MovePanelToTargetMapping.BudgetFrom(request);

        ApplicationLog.MovePanelStarted(logger, request.TargetDegrees, motors.Count, budget.MaxSteps);

        ClosedLoopMoveResult result = await ClosedLoopMoveCoordinator
            .MoveAsync(tiltSensorPin, motors, request.TargetDegrees, budget, sensor, actuator, clock, cancellationToken)
            .ConfigureAwait(false);

        LogResult(result);
        return MovePanelToTargetMapping.ToWire(result);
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
