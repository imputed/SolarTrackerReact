using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Application.Mapping;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Logging;
using SolarTracker.SoCContracts.Realtime.Contracts.Requests;
using SolarTracker.SoCContracts.Realtime.Contracts.Responses;

namespace SolarTracker.SoCInterface.Application.UseCases;

internal sealed class MovePanelToTargetUseCase(
    ITiltSensor sensor,
    ILinearMotorActuator actuator,
    IStepClock clock,
    IGpioPinSetProvider pinSetProvider,
    ILogger<MovePanelToTargetUseCase> logger)
{
    internal async ValueTask<MovePanelToTargetResponse> ExecuteAsync(
        MovePanelToTargetRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        ConfiguredGpioPinSet pinSet = pinSetProvider.GetRequired(request.SolarModuleGuid);
        I2cSensorEndpoint tiltSensor = pinSet.TiltSensor;
        IReadOnlyList<LinearMotor> motors = pinSet.LinearMotors;
        ClosedLoopMoveBudget budget = request.ToBudget();

        SoCInterfaceLog.Application.MovePanelStarted(logger, request.TargetDegrees, motors.Count, budget.MaxSteps);

        ClosedLoopMoveResult result = await ClosedLoopMoveCoordinator
            .MoveAsync(tiltSensor, motors, request.TargetDegrees, budget, sensor, actuator, clock, cancellationToken)
            .ConfigureAwait(false);

        LogResult(result);
        return result.ToWire();
    }

    private void LogResult(ClosedLoopMoveResult result)
    {
        switch (result.Outcome)
        {
            case ClosedLoopMoveOutcome.Success:
                SoCInterfaceLog.Application.MovePanelSucceeded(logger, result.FinalMeasurement!.Value.Degrees);
                break;
            case ClosedLoopMoveOutcome.ThresholdNotMet:
                SoCInterfaceLog.Application.MovePanelThresholdNotMet(logger, result.FinalMeasurement!.Value.Degrees);
                break;
            case ClosedLoopMoveOutcome.MovementFailed:
            case ClosedLoopMoveOutcome.MovementStepReverted:
            case ClosedLoopMoveOutcome.MovementRecoveryFailed:
                SoCInterfaceLog.Application.MovePanelMotorFailed(
                    logger,
                    result.Outcome,
                    result.FailedMotorId ?? 0,
                    result.FailureMessage ?? string.Empty,
                    result.RecoveryFailureMessage ?? string.Empty);
                break;
        }
    }
}
