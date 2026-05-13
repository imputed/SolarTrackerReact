namespace SolarTracker.Application.Realtime;

/// <summary>
/// Method names exchanged over the <c>/hubs/soc-interface</c> SignalR endpoint.
/// Centralised so backend handlers and the SoC client agree on a single source
/// of truth without depending on each other's transports.
/// </summary>
public static class SoCInterfaceHubMethods
{
    public const string HubPath = "/hubs/soc-interface";

    /// <summary>Methods invoked by the SoC on the server.</summary>
    public static class Server
    {
        /// <summary>Lightweight keep-alive ping used during connectivity probes.</summary>
        public const string Heartbeat = nameof(Heartbeat);
    }

    /// <summary>Methods the backend invokes on the connected SoC.</summary>
    public static class Client
    {
        /// <summary>Drive the linear-motor pin pair high in the move-up direction.</summary>
        public const string MoveUp = nameof(MoveUp);

        /// <summary>Drive the linear-motor pin pair high in the move-down direction.</summary>
        public const string MoveDown = nameof(MoveDown);

        /// <summary>Release both linear-motor pins (idle).</summary>
        public const string Stop = nameof(Stop);

        /// <summary>Read a single tilt measurement from the configured sensor.</summary>
        public const string ReadTilt = nameof(ReadTilt);

        /// <summary>
        /// Run a closed-loop iteration on the SoC that drives a solar panel to a
        /// target tilt and returns the final measurement (or a failure diagnostic).
        /// </summary>
        public const string MovePanelToTarget = nameof(MovePanelToTarget);
    }
}
