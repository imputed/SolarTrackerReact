using Microsoft.Extensions.Logging;

namespace SolarTracker.Api.Logging;

internal static partial class ApiLog
{
    [LoggerMessage(EventId = 3000, Level = LogLevel.Error, Message = "Unhandled exception.")]
    internal static partial void UnhandledException(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 3001, Level = LogLevel.Error, Message = "Create for {EntityName} returned id {EntityId}, but the entity could not be loaded afterwards.")]
    internal static partial void CreatePersistenceReadFailed(ILogger logger, string entityName, int entityId);

    [LoggerMessage(EventId = 3003, Level = LogLevel.Warning, Message = "MoveToOptimum returned a conflict for solar panel {SolarPanelId}. {Code}: {Message}")]
    internal static partial void SolarPanelMoveToOptimumConflict(
        ILogger logger,
        int solarPanelId,
        string code,
        string message);

    [LoggerMessage(EventId = 3004, Level = LogLevel.Warning, Message = "Live instrumentation read returned a conflict for solar panel {SolarPanelId}. {Message}")]
    internal static partial void SolarPanelLiveInstrumentationConflict(
        ILogger logger,
        int solarPanelId,
        string message);

    [LoggerMessage(EventId = 3005, Level = LogLevel.Warning, Message = "Linear motor command {Command} returned a conflict for solar panel {SolarPanelId}. {Message}")]
    internal static partial void LinearMotorCommandConflict(
        ILogger logger,
        string command,
        int solarPanelId,
        string message);

    [LoggerMessage(EventId = 3100, Level = LogLevel.Information, Message = "SoC device {SoCDeviceId} (installation site {InstallationSiteId}) connected on {ConnectionId}.")]
    internal static partial void SoCDeviceConnected(
        ILogger logger,
        int soCDeviceId,
        int installationSiteId,
        string connectionId);

    [LoggerMessage(EventId = 3101, Level = LogLevel.Information, Message = "SoC device {SoCDeviceId} disconnected from {ConnectionId}.")]
    internal static partial void SoCDeviceDisconnected(
        ILogger logger,
        int soCDeviceId,
        string connectionId);

    [LoggerMessage(EventId = 3102, Level = LogLevel.Warning, Message = "SoC device authentication rejected: {Reason}.")]
    internal static partial void SoCDeviceAuthenticationFailed(ILogger logger, string reason);

    [LoggerMessage(EventId = 3103, Level = LogLevel.Debug, Message = "SoC device {SoCDeviceId} authenticated successfully.")]
    internal static partial void SoCDeviceAuthenticated(ILogger logger, int soCDeviceId);

    [LoggerMessage(EventId = 3104, Level = LogLevel.Warning, Message = "Hub connection for device {SoCDeviceId} arrived without claims; rejecting.")]
    internal static partial void SoCDeviceHubConnectionMissingClaims(ILogger logger, int soCDeviceId);

    [LoggerMessage(EventId = 3105, Level = LogLevel.Warning, Message = "SoC device {SoCDeviceId} reconnected from {NewConnectionId}; previous connection {DisplacedConnectionId} dropped from the registry.")]
    internal static partial void SoCDeviceConnectionDisplaced(
        ILogger logger,
        int soCDeviceId,
        string displacedConnectionId,
        string newConnectionId);

    [LoggerMessage(EventId = 3106, Level = LogLevel.Warning, Message = "Installation site {InstallationSiteId} reassigned from device {DisplacedDeviceId} to device {SoCDeviceId}; previous mapping evicted.")]
    internal static partial void SoCDeviceInstallationSiteReassigned(
        ILogger logger,
        int installationSiteId,
        int displacedDeviceId,
        int soCDeviceId);

    [LoggerMessage(EventId = 3107, Level = LogLevel.Information, Message = "SoC device {SoCDeviceId} at installation site {InstallationSiteId} notified on {ConnectionId} that pairing was revoked.")]
    internal static partial void SoCDevicePairingRevokedDisconnectSent(
        ILogger logger,
        int soCDeviceId,
        int installationSiteId,
        string connectionId);

    [LoggerMessage(
        EventId = 3109,
        Level = LogLevel.Warning,
        Message = "SoCInterface mode is Fake: steering and sensor reads are simulated in the Backend container and are not sent to a SoC worker. Set SOC_INTERFACE_MODE=SignalR when using SolarTracker.SoCInterface.")]
    internal static partial void SoCInterfaceFakeModeActive(ILogger logger);

    [LoggerMessage(EventId = 3110, Level = LogLevel.Information, Message = "SoCInterface mode is SignalR: hardware commands are dispatched through /hubs/soc-interface.")]
    internal static partial void SoCInterfaceSignalRModeActive(ILogger logger);

    [LoggerMessage(EventId = 3108, Level = LogLevel.Warning, Message = "SoC device {SoCDeviceId} at installation site {InstallationSiteId} could not be notified on {ConnectionId} that pairing was revoked.")]
    internal static partial void SoCDevicePairingRevokedDisconnectFailed(
        ILogger logger,
        int soCDeviceId,
        int installationSiteId,
        string connectionId,
        Exception exception);
}
