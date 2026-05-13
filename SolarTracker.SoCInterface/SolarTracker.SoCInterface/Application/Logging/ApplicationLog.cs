using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Application.Logging;

internal static partial class ApplicationLog
{
    [LoggerMessage(EventId = 3001, Level = LogLevel.Information, Message = "Applying steering {Direction} on pins up={MoveUpPin} down={MoveDownPin}.")]
    internal static partial void ApplyingSteering(ILogger logger, SteeringDirection direction, int moveUpPin, int moveDownPin);

    [LoggerMessage(EventId = 3002, Level = LogLevel.Information, Message = "Stopping steering on pins up={MoveUpPin} down={MoveDownPin}.")]
    internal static partial void StoppingSteering(ILogger logger, int moveUpPin, int moveDownPin);

    [LoggerMessage(EventId = 3003, Level = LogLevel.Debug, Message = "Read tilt {Degrees}° on GPIO pin {GpioPin}.")]
    internal static partial void ReadTilt(ILogger logger, double degrees, int gpioPin);

    [LoggerMessage(EventId = 3010, Level = LogLevel.Information, Message = "Move panel to target {TargetDegrees}° with {MotorCount} motors (budget {MaxSteps} steps).")]
    internal static partial void MovePanelStarted(ILogger logger, double targetDegrees, int motorCount, int maxSteps);

    [LoggerMessage(EventId = 3011, Level = LogLevel.Information, Message = "Move panel succeeded; final tilt {FinalDegrees}°.")]
    internal static partial void MovePanelSucceeded(ILogger logger, double finalDegrees);

    [LoggerMessage(EventId = 3012, Level = LogLevel.Warning, Message = "Move panel exhausted its iteration budget at {FinalDegrees}° without meeting the threshold.")]
    internal static partial void MovePanelThresholdNotMet(ILogger logger, double finalDegrees);

    [LoggerMessage(EventId = 3013, Level = LogLevel.Error, Message = "Move panel ended with {Outcome} on motor {FailedMotorId}. Failure: '{FailureMessage}'. RecoveryFailure: '{RecoveryFailureMessage}'.")]
    internal static partial void MovePanelMotorFailed(
        ILogger logger,
        ClosedLoopMoveOutcome outcome,
        int failedMotorId,
        string failureMessage,
        string recoveryFailureMessage);
}
