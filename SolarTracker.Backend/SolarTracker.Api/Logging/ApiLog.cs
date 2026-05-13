using Microsoft.Extensions.Logging;

namespace SolarTracker.Api.Logging;

internal static partial class ApiLog
{
    [LoggerMessage(EventId = 3000, Level = LogLevel.Error, Message = "Unhandled exception.")]
    internal static partial void UnhandledException(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 3001, Level = LogLevel.Error, Message = "Create for {EntityName} returned id {EntityId}, but the entity could not be loaded afterwards.")]
    internal static partial void CreatePersistenceReadFailed(ILogger logger, string entityName, int entityId);

    [LoggerMessage(EventId = 3003, Level = LogLevel.Warning, Message = "MoveToOptimum returned a conflict for installation site {InstallationSiteId}. {Code}: {Message}")]
    internal static partial void InstallationSiteMoveToOptimumConflict(
        ILogger logger,
        int installationSiteId,
        string code,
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
}
