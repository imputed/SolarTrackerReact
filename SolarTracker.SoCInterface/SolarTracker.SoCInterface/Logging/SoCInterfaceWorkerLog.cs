using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Enums;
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
}
