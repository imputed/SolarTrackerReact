using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Logging;

internal static partial class SoCInterfaceLog
{
    internal static partial class Application
    {
        [LoggerMessage(EventId = 3001, Level = LogLevel.Information, Message = "Applying steering {Direction} on pins up={MoveUpPin} down={MoveDownPin}.")]
        internal static partial void ApplyingSteering(ILogger logger, SteeringDirection direction, int moveUpPin, int moveDownPin);

        [LoggerMessage(EventId = 3002, Level = LogLevel.Information, Message = "Stopping steering on pins up={MoveUpPin} down={MoveDownPin}.")]
        internal static partial void StoppingSteering(ILogger logger, int moveUpPin, int moveDownPin);

        [LoggerMessage(EventId = 3003, Level = LogLevel.Debug, Message = "Read tilt {Degrees}° on I2C channel {MultiplexerChannel}.")]
        internal static partial void ReadTilt(ILogger logger, double degrees, int multiplexerChannel);

        [LoggerMessage(EventId = 3010, Level = LogLevel.Information, Message = "Move panel to target {TargetDegrees}° with {MotorCount} motors (budget {MaxSteps} steps).")]
        internal static partial void MovePanelStarted(ILogger logger, double targetDegrees, int motorCount, int maxSteps);

        [LoggerMessage(EventId = 3011, Level = LogLevel.Information, Message = "Move panel succeeded; final tilt {FinalDegrees}°.")]
        internal static partial void MovePanelSucceeded(ILogger logger, double finalDegrees);

        [LoggerMessage(EventId = 3012, Level = LogLevel.Warning, Message = "Move panel exhausted its iteration budget at {FinalDegrees}° without meeting the threshold.")]
        internal static partial void MovePanelThresholdNotMet(ILogger logger, double finalDegrees);

        [LoggerMessage(EventId = 3013, Level = LogLevel.Error, Message = "Move panel ended with {Outcome} on motor {FailedMotorId}. Failure: '{FailureMessage}'. RecoveryFailure: '{RecoveryFailureMessage}'.")]
        internal static partial void MovePanelMotorFailed(ILogger logger, ClosedLoopMoveOutcome outcome, int failedMotorId, string failureMessage, string recoveryFailureMessage);

        [LoggerMessage(EventId = 3020, Level = LogLevel.Error, Message = "Panel instrumentation incomplete for installation site {InstallationSiteId}: tilt available, current capability disabled.")]
        internal static partial void PanelInstrumentationPartialTiltOnly(ILogger logger, int installationSiteId);

        [LoggerMessage(EventId = 3021, Level = LogLevel.Error, Message = "Panel instrumentation incomplete for installation site {InstallationSiteId}: current available, tilt capability disabled.")]
        internal static partial void PanelInstrumentationPartialCurrentOnly(ILogger logger, int installationSiteId);

        [LoggerMessage(EventId = 3022, Level = LogLevel.Error, Message = "Panel instrumentation unsupported for installation site {InstallationSiteId}: neither tilt nor current capability is enabled.")]
        internal static partial void PanelInstrumentationUnsupported(ILogger logger, int installationSiteId);

        [LoggerMessage(EventId = 3040, Level = LogLevel.Warning, Message = "No device token available; entering pairing flow.")]
        internal static partial void PairingFlowEntering(ILogger logger);

        [LoggerMessage(EventId = 3041, Level = LogLevel.Warning, Message = "PAIRING REQUIRED: open the SolarTracker frontend at {VerificationUri} and enter user code {FormattedUserCode} (expires in {ExpiresInSeconds}s).")]
        internal static partial void PairingFlowAwaitingApproval(ILogger logger, string formattedUserCode, string verificationUri, int expiresInSeconds);

        [LoggerMessage(EventId = 3042, Level = LogLevel.Information, Message = "Pairing approved; device token persisted.")]
        internal static partial void PairingFlowApproved(ILogger logger);

        [LoggerMessage(EventId = 3043, Level = LogLevel.Warning, Message = "Pairing user code {FormattedUserCode} denied; restarting pairing flow.")]
        internal static partial void PairingFlowDenied(ILogger logger, string formattedUserCode);

        [LoggerMessage(EventId = 3044, Level = LogLevel.Warning, Message = "Pairing user code {FormattedUserCode} expired before approval; restarting pairing flow.")]
        internal static partial void PairingFlowExpired(ILogger logger, string formattedUserCode);

        [LoggerMessage(EventId = 3045, Level = LogLevel.Error, Message = "Pairing transport failure; will retry after backoff.")]
        internal static partial void PairingFlowTransportFailed(ILogger logger, Exception exception);

        [LoggerMessage(EventId = 3046, Level = LogLevel.Error, Message = "Pairing returned an approved status without a token; treating as transient failure and restarting.")]
        internal static partial void PairingFlowMissingToken(ILogger logger);

        [LoggerMessage(EventId = 3047, Level = LogLevel.Information, Message = "Loaded persisted device token from store.")]
        internal static partial void DeviceTokenLoadedFromStore(ILogger logger);

        [LoggerMessage(EventId = 3048, Level = LogLevel.Information, Message = "Using device token from explicit configuration override.")]
        internal static partial void DeviceTokenLoadedFromConfiguration(ILogger logger);

        [LoggerMessage(
            EventId = 3049,
            Level = LogLevel.Error,
            Message = "Cannot reach the Backend. Retrying again (attempt {Attempt}/{MaxAttempts}).")]
        internal static partial void PairingFlowBackendUnreachable(
            ILogger logger,
            int attempt,
            int maxAttempts);

        [LoggerMessage(
            EventId = 3050,
            Level = LogLevel.Critical,
            Message = "Cannot reach the Backend. Giving up after {MaxAttempts} attempts. Shutting down.")]
        internal static partial void PairingFlowBackendUnreachableGivingUp(
            ILogger logger,
            int maxAttempts);

        [LoggerMessage(
            EventId = 3051,
            Level = LogLevel.Critical,
            Message = "Pairing stopped because the Backend hardware type catalog does not contain the configured type keys: {MissingHardwareTypeKeys}.")]
        internal static partial void PairingFlowHardwareTypesMissing(
            ILogger logger,
            string missingHardwareTypeKeys);
    }
}
