using Microsoft.Extensions.Logging;

namespace SolarTracker.Application.Logging;

internal static partial class ApplicationLog
{
    [LoggerMessage(EventId = 1000, Level = LogLevel.Information, Message = "Created installation site {InstallationSiteId} with name '{Name}'.")]
    internal static partial void CreatedInstallationSite(ILogger logger, int installationSiteId, string name);

    [LoggerMessage(EventId = 1001, Level = LogLevel.Information, Message = "Updated installation site {InstallationSiteId}.")]
    internal static partial void UpdatedInstallationSite(ILogger logger, int installationSiteId);

    [LoggerMessage(EventId = 1002, Level = LogLevel.Information, Message = "Deleted installation site {InstallationSiteId}.")]
    internal static partial void DeletedInstallationSite(ILogger logger, int installationSiteId);

    [LoggerMessage(
        EventId = 1005,
        Level = LogLevel.Information,
        Message = "Revoked configured pairing for installation site {InstallationSiteId}; live connection dropped for device {DisconnectedDeviceId}; deleted device {DeletedDeviceId}.")]
    internal static partial void RevokedConfiguredInstallationSitePairing(
        ILogger logger,
        int installationSiteId,
        int disconnectedDeviceId,
        int? deletedDeviceId);

    [LoggerMessage(EventId = 1003, Level = LogLevel.Information, Message = "Created solar panel {SolarPanelId} for installation site {InstallationSiteId}.")]
    internal static partial void CreatedSolarPanel(ILogger logger, int solarPanelId, int installationSiteId);

    [LoggerMessage(EventId = 1004, Level = LogLevel.Information, Message = "Updated solar panel {SolarPanelId}.")]
    internal static partial void UpdatedSolarPanel(ILogger logger, int solarPanelId);

    [LoggerMessage(EventId = 1005, Level = LogLevel.Information, Message = "Deleted solar panel {SolarPanelId}.")]
    internal static partial void DeletedSolarPanel(ILogger logger, int solarPanelId);

    [LoggerMessage(EventId = 1006, Level = LogLevel.Debug, Message = "Retrieved current position for solar panel {SolarPanelId}. Current {CurrentPosition}, optimal {OptimalPosition}.")]
    internal static partial void RetrievedSolarPanelCurrentPosition(
        ILogger logger,
        int solarPanelId,
        double currentPosition,
        double optimalPosition);

    [LoggerMessage(EventId = 1007, Level = LogLevel.Warning, Message = "Current position for solar panel {SolarPanelId} could not be retrieved. {Code}: {Message}")]
    internal static partial void SolarPanelCurrentPositionUnavailable(
        ILogger logger,
        int solarPanelId,
        string code,
        string message);

    [LoggerMessage(EventId = 1010, Level = LogLevel.Information, Message = "Created linear motor {LinearMotorId} for solar panel {SolarPanelId}.")]
    internal static partial void CreatedLinearMotor(ILogger logger, int linearMotorId, int solarPanelId);

    [LoggerMessage(EventId = 1011, Level = LogLevel.Information, Message = "Updated linear motor {LinearMotorId}.")]
    internal static partial void UpdatedLinearMotor(ILogger logger, int linearMotorId);

    [LoggerMessage(EventId = 1012, Level = LogLevel.Information, Message = "Deleted linear motor {LinearMotorId}.")]
    internal static partial void DeletedLinearMotor(ILogger logger, int linearMotorId);

    [LoggerMessage(EventId = 1013, Level = LogLevel.Information, Message = "Created tilt measuring unit {TiltMeasuringUnitId} for solar panel {SolarPanelId}.")]
    internal static partial void CreatedTiltMeasuringUnit(ILogger logger, int tiltMeasuringUnitId, int solarPanelId);

    [LoggerMessage(EventId = 1014, Level = LogLevel.Information, Message = "Updated tilt measuring unit {TiltMeasuringUnitId}.")]
    internal static partial void UpdatedTiltMeasuringUnit(ILogger logger, int tiltMeasuringUnitId);

    [LoggerMessage(EventId = 1015, Level = LogLevel.Information, Message = "Deleted tilt measuring unit {TiltMeasuringUnitId}.")]
    internal static partial void DeletedTiltMeasuringUnit(ILogger logger, int tiltMeasuringUnitId);

    [LoggerMessage(EventId = 1016, Level = LogLevel.Information, Message = "Created current measuring unit {CurrentMeasuringUnitId} for solar panel {SolarPanelId}.")]
    internal static partial void CreatedCurrentMeasuringUnit(ILogger logger, int currentMeasuringUnitId, int solarPanelId);

    [LoggerMessage(EventId = 1017, Level = LogLevel.Information, Message = "Updated current measuring unit {CurrentMeasuringUnitId}.")]
    internal static partial void UpdatedCurrentMeasuringUnit(ILogger logger, int currentMeasuringUnitId);

    [LoggerMessage(EventId = 1018, Level = LogLevel.Information, Message = "Deleted current measuring unit {CurrentMeasuringUnitId}.")]
    internal static partial void DeletedCurrentMeasuringUnit(ILogger logger, int currentMeasuringUnitId);

    [LoggerMessage(EventId = 1019, Level = LogLevel.Warning, Message = "Solar panel {SolarPanelId} was not found while reading solar tracking configuration.")]
    internal static partial void SolarPanelNotFoundForTrackingConfiguration(ILogger logger, int solarPanelId);

    [LoggerMessage(EventId = 1020, Level = LogLevel.Debug, Message = "Retrieved solar tracking configuration for solar panel {SolarPanelId}.")]
    internal static partial void RetrievedSolarTrackingConfiguration(ILogger logger, int solarPanelId);

    [LoggerMessage(EventId = 1021, Level = LogLevel.Information, Message = "Updated solar tracking configuration for solar panel {SolarPanelId}. Threshold {PositionThresholdDegrees}, duration {StepDurationMs}, max steps {MaxAdjustmentSteps}, enabled {Enabled}.")]
    internal static partial void UpdatedSolarTrackingConfiguration(
        ILogger logger,
        int solarPanelId,
        double positionThresholdDegrees,
        int stepDurationMs,
        int maxAdjustmentSteps,
        bool enabled);

    [LoggerMessage(EventId = 1025, Level = LogLevel.Debug, Message = "Retrieved solar optimization schedule configuration. Interval {IntervalMinutes} minutes.")]
    internal static partial void RetrievedSolarOptimizationScheduleConfiguration(ILogger logger, int intervalMinutes);

    [LoggerMessage(EventId = 1026, Level = LogLevel.Information, Message = "Updated solar optimization schedule configuration. Interval {IntervalMinutes} minutes.")]
    internal static partial void UpdatedSolarOptimizationScheduleConfiguration(ILogger logger, int intervalMinutes);

    [LoggerMessage(EventId = 1027, Level = LogLevel.Information, Message = "MoveToOptimum completed for solar panel {SolarPanelId}.")]
    internal static partial void SolarPanelMoveToOptimumCompleted(ILogger logger, int solarPanelId);

    [LoggerMessage(EventId = 1028, Level = LogLevel.Warning, Message = "MoveToOptimum failed for solar panel {SolarPanelId}. {Code}: {Message}")]
    internal static partial void SolarPanelMoveToOptimumFailed(
        ILogger logger,
        int solarPanelId,
        string code,
        string message);

    [LoggerMessage(EventId = 1029, Level = LogLevel.Debug, Message = "MoveToOptimum skipped for solar panel {SolarPanelId}: tracking disabled.")]
    internal static partial void SolarPanelMoveToOptimumSkippedDisabled(ILogger logger, int solarPanelId);

    [LoggerMessage(EventId = 1041, Level = LogLevel.Information, Message = "Deleted SoC device {SoCDeviceId}.")]
    internal static partial void DeletedSoCDevice(ILogger logger, int soCDeviceId);

    [LoggerMessage(EventId = 1050, Level = LogLevel.Warning, Message = "GPIO pin assignment rejected for solar panel {SolarPanelId}: {ConflictCount} conflict(s).")]
    internal static partial void GpioPinAssignmentRejected(ILogger logger, int solarPanelId, int conflictCount);

    [LoggerMessage(EventId = 1070, Level = LogLevel.Information, Message = "Persisted panel instrumentation sample for solar panel {SolarPanelId} at {RecordedAtUtc}: tilt {TiltDegrees}°, current {CurrentMilliamps} mA.")]
    internal static partial void PanelInstrumentationSamplePersisted(
        ILogger logger,
        int solarPanelId,
        DateTime recordedAtUtc,
        double tiltDegrees,
        double currentMilliamps);

    [LoggerMessage(EventId = 1071, Level = LogLevel.Error, Message = "Panel instrumentation sample not persisted for solar panel {SolarPanelId}: incomplete SoC response (tilt={TiltDegrees}, current mA={CurrentMilliamps}).")]
    internal static partial void PanelInstrumentationSampleSkippedIncomplete(
        ILogger logger,
        int solarPanelId,
        double? tiltDegrees,
        double? currentMilliamps);

    [LoggerMessage(EventId = 1072, Level = LogLevel.Warning, Message = "Panel instrumentation capture skipped for solar panel {SolarPanelId}: panel not found.")]
    internal static partial void PanelInstrumentationCapturePanelMissing(ILogger logger, int solarPanelId);

    [LoggerMessage(EventId = 1073, Level = LogLevel.Warning, Message = "Panel instrumentation capture skipped for solar panel {SolarPanelId}: missing tilt or current measuring unit.")]
    internal static partial void PanelInstrumentationCaptureMissingSensors(ILogger logger, int solarPanelId);

    [LoggerMessage(EventId = 1074, Level = LogLevel.Warning, Message = "Panel instrumentation capture failed for solar panel {SolarPanelId}. {Code}: {Message}")]
    internal static partial void PanelInstrumentationCaptureFailed(
        ILogger logger,
        int solarPanelId,
        string code,
        string message);

    [LoggerMessage(EventId = 1075, Level = LogLevel.Debug, Message = "Retrieved panel instrumentation capture schedule. Interval {IntervalMinutes} minutes.")]
    internal static partial void RetrievedPanelInstrumentationCaptureScheduleConfiguration(ILogger logger, int intervalMinutes);

    [LoggerMessage(EventId = 1076, Level = LogLevel.Information, Message = "Updated panel instrumentation capture schedule. Interval {IntervalMinutes} minutes.")]
    internal static partial void UpdatedPanelInstrumentationCaptureScheduleConfiguration(ILogger logger, int intervalMinutes);

    [LoggerMessage(EventId = 1080, Level = LogLevel.Information, Message = "SoC device pairing started for user code {UserCode}; expires at {ExpiresAt}.")]
    internal static partial void SoCDevicePairingStarted(ILogger logger, string userCode, DateTimeOffset expiresAt);

    [LoggerMessage(EventId = 1081, Level = LogLevel.Information, Message = "SoC device pairing {UserCode} approved for installation site {InstallationSiteId}; issued device {SoCDeviceId}.")]
    internal static partial void SoCDevicePairingApproved(
        ILogger logger,
        string userCode,
        int installationSiteId,
        int soCDeviceId);

    [LoggerMessage(EventId = 1082, Level = LogLevel.Information, Message = "SoC device pairing {UserCode} denied.")]
    internal static partial void SoCDevicePairingDenied(ILogger logger, string userCode);

    [LoggerMessage(EventId = 1083, Level = LogLevel.Warning, Message = "SoC device pairing rejected for user code {UserCode}. {Code}: {Message}")]
    internal static partial void SoCDevicePairingRejected(
        ILogger logger,
        string userCode,
        string code,
        string message);

    [LoggerMessage(EventId = 1084, Level = LogLevel.Information, Message = "SoC device pairing token consumed; issued for device {SoCDeviceId}.")]
    internal static partial void SoCDevicePairingTokenConsumed(ILogger logger, int soCDeviceId);

    [LoggerMessage(EventId = 1085, Level = LogLevel.Debug, Message = "SoC device pairing sweep removed {Removed} expired pairing(s).")]
    internal static partial void SoCDevicePairingExpiredSwept(ILogger logger, int removed);

    [LoggerMessage(EventId = 1086, Level = LogLevel.Information, Message = "SoC device pairing {UserCode} replaced stale device {ReplacedSoCDeviceId} on installation site {InstallationSiteId} (no live connection).")]
    internal static partial void SoCDevicePairingReplacedStaleDevice(
        ILogger logger,
        string userCode,
        int installationSiteId,
        int replacedSoCDeviceId);
}
