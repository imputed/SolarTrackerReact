using System.Globalization;
using SolarTracker.Domain.Enums;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Domain.Errors;

public static class DomainTextCatalog
{
    public static class Gpio
    {
        private const string PinAlreadyAssignedTemplate =
            "GPIO pin {0} is already assigned within the installation site (existing owner: {1} #{2}).";
        private const string PinConflictSummaryTemplate =
            "GPIO pin assignment rejected: {0} conflict(s) detected within the installation site.";

        public static string PinAlreadyAssigned(int pin, GpioPinOwnerKind existingOwnerKind, int existingOwnerEntityId) =>
            string.Format(
                CultureInfo.InvariantCulture,
                PinAlreadyAssignedTemplate,
                pin,
                existingOwnerKind,
                existingOwnerEntityId);

        public static string PinConflictSummary(int conflictCount) =>
            string.Format(CultureInfo.InvariantCulture, PinConflictSummaryTemplate, conflictCount);
    }

    public static class SolarPanel
    {
        private const string PositionRequiresTiltMeasuringUnitMessage =
            "Solar panel position requires a tilt measuring unit.";
        private const string MovementRequiresLinearMotorsMessage =
            "Solar panel movement requires at least one linear motor.";
        private const string UnsupportedMovementValidationResultTemplate =
            "Unsupported solar panel movement validation result '{0}'.";
        private const string OptimizationRequiresInstallationSiteTemplate =
            "Solar panel {0} optimization requires its installation site to be loaded.";
        private const string OptimizationRequiresSolarTrackingConfigurationTemplate =
            "Solar panel {0} optimization requires a solar tracking configuration.";

        public static string PositionRequiresTiltMeasuringUnit() => PositionRequiresTiltMeasuringUnitMessage;

        public static string MovementRequiresLinearMotors() => MovementRequiresLinearMotorsMessage;

        public static string UnsupportedMovementValidationResult(
            SolarPanelMovementValidationResult validationResult) =>
            string.Format(
                CultureInfo.InvariantCulture,
                UnsupportedMovementValidationResultTemplate,
                validationResult);

        public static string OptimizationRequiresInstallationSite(int solarPanelId) =>
            string.Format(
                CultureInfo.InvariantCulture,
                OptimizationRequiresInstallationSiteTemplate,
                solarPanelId);

        public static string OptimizationRequiresSolarTrackingConfiguration(int solarPanelId) =>
            string.Format(
                CultureInfo.InvariantCulture,
                OptimizationRequiresSolarTrackingConfigurationTemplate,
                solarPanelId);
    }

    public static class InstallationSite
    {
        private const string PositionRequiresSolarPanelsMessage =
            "Installation site position requires at least one solar panel.";

        public static string PositionRequiresSolarPanels() => PositionRequiresSolarPanelsMessage;
    }
}
