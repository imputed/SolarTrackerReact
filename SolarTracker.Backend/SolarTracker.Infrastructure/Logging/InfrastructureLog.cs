using Microsoft.Extensions.Logging;

namespace SolarTracker.Infrastructure.Logging;

internal static partial class InfrastructureLog
{
    [LoggerMessage(EventId = 2002, Level = LogLevel.Warning, Message = "Automatic optimization threw for solar panel {SolarPanelId}. {Message}")]
    internal static partial void AutomaticOptimizationThrew(ILogger logger, int solarPanelId, string message, Exception exception);

    [LoggerMessage(EventId = 2003, Level = LogLevel.Error, Message = "Automatic solar panel optimization loop failed.")]
    internal static partial void AutomaticOptimizationLoopFailed(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 2005, Level = LogLevel.Debug, Message = "Simulating MoveUp for installation site {InstallationSiteId} solar panel {SolarPanelId} linear motor {LinearMotorId}.")]
    internal static partial void SimulatingMoveUp(ILogger logger, int installationSiteId, int solarPanelId, int linearMotorId);

    [LoggerMessage(EventId = 2006, Level = LogLevel.Debug, Message = "Simulating MoveDown for installation site {InstallationSiteId} solar panel {SolarPanelId} linear motor {LinearMotorId}.")]
    internal static partial void SimulatingMoveDown(ILogger logger, int installationSiteId, int solarPanelId, int linearMotorId);

    [LoggerMessage(EventId = 2012, Level = LogLevel.Debug, Message = "Simulating Stop for installation site {InstallationSiteId} solar panel {SolarPanelId} linear motor {LinearMotorId}.")]
    internal static partial void SimulatingStop(ILogger logger, int installationSiteId, int solarPanelId, int linearMotorId);

    [LoggerMessage(EventId = 2008, Level = LogLevel.Debug, Message = "Simulating tilt read for installation site {InstallationSiteId} measuring unit {TiltMeasuringUnitId} on GPIO pin {GpioPin}.")]
    internal static partial void SimulatingTiltRead(ILogger logger, int installationSiteId, int tiltMeasuringUnitId, int gpioPin);

    [LoggerMessage(EventId = 2015, Level = LogLevel.Debug, Message = "Simulating closed-loop panel move for installation site {InstallationSiteId} solar panel {SolarPanelId} to target {TargetDegrees}°.")]
    internal static partial void SimulatingPanelMove(ILogger logger, int installationSiteId, int solarPanelId, double targetDegrees);

    [LoggerMessage(EventId = 2020, Level = LogLevel.Error, Message = "Panel instrumentation capture loop failed.")]
    internal static partial void PanelInstrumentationCaptureLoopFailed(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 2021, Level = LogLevel.Debug, Message = "Simulating panel instrumentation read for installation site {InstallationSiteId} solar panel {SolarPanelId}.")]
    internal static partial void SimulatingPanelInstrumentationRead(
        ILogger logger,
        int installationSiteId,
        int solarPanelId);
}
