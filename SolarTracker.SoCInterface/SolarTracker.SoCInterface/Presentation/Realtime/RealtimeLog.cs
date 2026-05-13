using Microsoft.Extensions.Logging;

namespace SolarTracker.SoCInterface.Presentation.Realtime;

internal static partial class RealtimeLog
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
