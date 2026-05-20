using Microsoft.Extensions.Logging;

namespace SolarTracker.Api.Realtime.Logging;

internal static partial class RealtimeLog
{
    [LoggerMessage(EventId = 3200, Level = LogLevel.Information,
        Message = "Dispatching {Method} to installation site {InstallationSiteId}; payload {@Payload}.")]
    internal static partial void BackendCommandSent(
        ILogger logger,
        string method,
        int installationSiteId,
        object payload);

    [LoggerMessage(EventId = 3201, Level = LogLevel.Information,
        Message = "Invoking {Method} on installation site {InstallationSiteId}; payload {@Payload}.")]
    internal static partial void BackendQueryInvoked(
        ILogger logger,
        string method,
        int installationSiteId,
        object payload);

    [LoggerMessage(EventId = 3202, Level = LogLevel.Information,
        Message = "Received {Method} response from installation site {InstallationSiteId}; payload {@Payload}.")]
    internal static partial void BackendQueryResponseReceived(
        ILogger logger,
        string method,
        int installationSiteId,
        object payload);
}
