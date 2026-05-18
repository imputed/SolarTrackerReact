using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Logging;

internal static partial class SoCInterfaceLog
{
    internal static partial class Worker
    {
        [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "SoCInterface worker started.")]
        internal static partial void Started(ILogger logger);

        [LoggerMessage(EventId = 2, Level = LogLevel.Information, Message = "SoCInterface worker stopped.")]
        internal static partial void Stopped(ILogger logger);
    }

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
        internal static partial void MovePanelMotorFailed(
            ILogger logger,
            ClosedLoopMoveOutcome outcome,
            int failedMotorId,
            string failureMessage,
            string recoveryFailureMessage);

        [LoggerMessage(EventId = 3020, Level = LogLevel.Error, Message = "Panel instrumentation incomplete for installation site {InstallationSiteId}: tilt available, current capability disabled.")]
        internal static partial void PanelInstrumentationPartialTiltOnly(ILogger logger, int installationSiteId);

        [LoggerMessage(EventId = 3021, Level = LogLevel.Error, Message = "Panel instrumentation incomplete for installation site {InstallationSiteId}: current available, tilt capability disabled.")]
        internal static partial void PanelInstrumentationPartialCurrentOnly(ILogger logger, int installationSiteId);

        [LoggerMessage(EventId = 3022, Level = LogLevel.Error, Message = "Panel instrumentation unsupported for installation site {InstallationSiteId}: neither tilt nor current capability is enabled.")]
        internal static partial void PanelInstrumentationUnsupported(ILogger logger, int installationSiteId);

        [LoggerMessage(EventId = 3040, Level = LogLevel.Warning, Message = "No device token available; entering pairing flow.")]
        internal static partial void PairingFlowEntering(ILogger logger);

        [LoggerMessage(
            EventId = 3041,
            Level = LogLevel.Warning,
            Message = "PAIRING REQUIRED: open the SolarTracker frontend at {VerificationUri} and enter user code {FormattedUserCode} (expires in {ExpiresInSeconds}s).")]
        internal static partial void PairingFlowAwaitingApproval(
            ILogger logger,
            string formattedUserCode,
            string verificationUri,
            int expiresInSeconds);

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

    internal static partial class Infrastructure
    {
        [LoggerMessage(EventId = 4001, Level = LogLevel.Debug, Message = "Fake actuator drive {Direction} on pins up={MoveUpPin} down={MoveDownPin}.")]
        internal static partial void FakeDrive(ILogger logger, SteeringDirection direction, int moveUpPin, int moveDownPin);

        [LoggerMessage(EventId = 4002, Level = LogLevel.Debug, Message = "Fake actuator stop on pins up={MoveUpPin} down={MoveDownPin}.")]
        internal static partial void FakeStop(ILogger logger, int moveUpPin, int moveDownPin);

        [LoggerMessage(EventId = 4003, Level = LogLevel.Debug, Message = "Fake tilt read {Degrees}° on I2C channel {MultiplexerChannel} address {DeviceAddress}.")]
        internal static partial void FakeTiltRead(ILogger logger, double degrees, int multiplexerChannel, int deviceAddress);

        [LoggerMessage(EventId = 4004, Level = LogLevel.Debug, Message = "Fake current read {Milliamps} mA on I2C channel {MultiplexerChannel} address {DeviceAddress}.")]
        internal static partial void FakeCurrentRead(ILogger logger, double milliamps, int multiplexerChannel, int deviceAddress);

        [LoggerMessage(EventId = 4011, Level = LogLevel.Information, Message = "GPIO drive {Direction} on pins up={MoveUpPin} down={MoveDownPin}.")]
        internal static partial void GpioDrive(ILogger logger, SteeringDirection direction, int moveUpPin, int moveDownPin);

        [LoggerMessage(EventId = 4012, Level = LogLevel.Information, Message = "GPIO stop on pins up={MoveUpPin} down={MoveDownPin}.")]
        internal static partial void GpioStop(ILogger logger, int moveUpPin, int moveDownPin);

        [LoggerMessage(EventId = 4013, Level = LogLevel.Debug, Message = "I2C tilt read {Degrees}° on channel {MultiplexerChannel} address {DeviceAddress}.")]
        internal static partial void I2cTiltRead(ILogger logger, double degrees, int multiplexerChannel, int deviceAddress);

        [LoggerMessage(EventId = 4014, Level = LogLevel.Debug, Message = "I2C current read {Milliamps} mA on channel {MultiplexerChannel} address {DeviceAddress}.")]
        internal static partial void I2cCurrentRead(ILogger logger, double milliamps, int multiplexerChannel, int deviceAddress);

        [LoggerMessage(EventId = 4030, Level = LogLevel.Information, Message = "Persisted device token to {Path}.")]
        internal static partial void DeviceTokenPersisted(ILogger logger, string path);

        [LoggerMessage(EventId = 4031, Level = LogLevel.Warning, Message = "Failed to load persisted device token from {Path}.")]
        internal static partial void DeviceTokenLoadFailed(ILogger logger, string path, Exception exception);

        [LoggerMessage(EventId = 4032, Level = LogLevel.Warning, Message = "Failed to restrict permissions on device token file {Path}; the token remains readable to the process owner only via inherited directory ACLs.")]
        internal static partial void DeviceTokenPermissionAdjustFailed(ILogger logger, string path, Exception exception);
    }

    internal static partial class Realtime
    {
        [LoggerMessage(EventId = 5001, Level = LogLevel.Information, Message = "Connecting SoC hub to {BackendUrl}.")]
        internal static partial void Connecting(ILogger logger, string backendUrl);

        [LoggerMessage(EventId = 5002, Level = LogLevel.Information, Message = "SoC hub connected.")]
        internal static partial void Connected(ILogger logger);

        [LoggerMessage(EventId = 5003, Level = LogLevel.Warning, Message = "SoC hub disconnected, attempting reconnect.")]
        internal static partial void Reconnecting(ILogger logger, Exception? exception);

        [LoggerMessage(EventId = 5004, Level = LogLevel.Information, Message = "SoC hub reconnected with connection id {ConnectionId}.")]
        internal static partial void Reconnected(ILogger logger, string? connectionId);

        [LoggerMessage(EventId = 5005, Level = LogLevel.Warning, Message = "SoC hub connection closed.")]
        internal static partial void Closed(ILogger logger, Exception? exception);

        [LoggerMessage(EventId = 5006, Level = LogLevel.Error, Message = "Initial SoC hub connect failed; the host will keep retrying via automatic reconnect.")]
        internal static partial void InitialConnectFailed(ILogger logger, Exception exception);

        [LoggerMessage(EventId = 5007, Level = LogLevel.Error, Message = "SoC hub handler for {Method} failed.")]
        internal static partial void HandlerFailed(ILogger logger, string method, Exception exception);

        [LoggerMessage(EventId = 5100, Level = LogLevel.Information,
            Message = "Received command {Method} from backend; payload {@Payload}.")]
        internal static partial void CommandReceived(ILogger logger, string method, object payload);

        [LoggerMessage(EventId = 5101, Level = LogLevel.Information,
            Message = "Received query {Method} from backend; payload {@Payload}.")]
        internal static partial void QueryReceived(ILogger logger, string method, object payload);

        [LoggerMessage(EventId = 5102, Level = LogLevel.Information,
            Message = "Returning {Method} response to backend; payload {@Payload}.")]
        internal static partial void QueryResponseReturned(ILogger logger, string method, object payload);
    }
}
