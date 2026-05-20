using Microsoft.Extensions.Logging;

namespace SolarTracker.SoCInterface.Logging;

internal static partial class SoCInterfaceLog
{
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

        [LoggerMessage(
            EventId = 5006,
            Level = LogLevel.Error,
            Message = "Initial SoC hub connect failed on attempt {Attempt}/{MaxAttempts}; retrying in {RetryDelaySeconds}s.")]
        internal static partial void InitialConnectFailed(
            ILogger logger,
            int attempt,
            int maxAttempts,
            double retryDelaySeconds,
            Exception exception);

        [LoggerMessage(EventId = 5007, Level = LogLevel.Error, Message = "SoC hub handler for {Method} failed.")]
        internal static partial void HandlerFailed(ILogger logger, string method, Exception exception);

        [LoggerMessage(
            EventId = 5008,
            Level = LogLevel.Critical,
            Message = "Initial SoC hub connect failed after {MaxAttempts} attempts. Shutting down.")]
        internal static partial void InitialConnectGivingUp(
            ILogger logger,
            int maxAttempts,
            Exception exception);

        [LoggerMessage(
            EventId = 5009,
            Level = LogLevel.Critical,
            Message = "SoC hub reconnect attempts exhausted after {MaxAttempts} attempts. Shutting down.")]
        internal static partial void ReconnectAttemptsExhausted(
            ILogger logger,
            int maxAttempts,
            Exception? exception);

        [LoggerMessage(EventId = 5100, Level = LogLevel.Information,
            Message = "Steering command {Method} received for panel {SolarPanelId}, module {SolarModuleGuid}.")]
        internal static partial void SteeringCommandReceived(
            ILogger logger,
            string method,
            int solarPanelId,
            Guid solarModuleGuid);

        [LoggerMessage(EventId = 5104, Level = LogLevel.Information,
            Message = "Steering command {Method} completed for panel {SolarPanelId}, module {SolarModuleGuid}.")]
        internal static partial void SteeringCommandCompleted(
            ILogger logger,
            string method,
            int solarPanelId,
            Guid solarModuleGuid);

        [LoggerMessage(EventId = 5101, Level = LogLevel.Information,
            Message = "Received query {Method} from backend; payload {@Payload}.")]
        internal static partial void QueryReceived(ILogger logger, string method, object payload);

        [LoggerMessage(EventId = 5102, Level = LogLevel.Information,
            Message = "Returning {Method} response to backend; payload {@Payload}.")]
        internal static partial void QueryResponseReturned(ILogger logger, string method, object payload);

        [LoggerMessage(EventId = 5103, Level = LogLevel.Warning, Message = "Backend revoked pairing; closing hub connection.")]
        internal static partial void PairingRevoked(ILogger logger);
    }
}
