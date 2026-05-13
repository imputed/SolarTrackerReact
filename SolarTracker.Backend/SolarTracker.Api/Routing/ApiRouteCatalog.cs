using System.Globalization;

namespace SolarTracker.Api.Routing;

internal static class ApiRouteCatalog
{
    private const string InstallationSiteByIdTemplate = "/api/v1/installation-sites/{0}";
    private const string SolarPanelByIdTemplate = "/api/v1/solar-panels/{0}";
    private const string LinearMotorByIdTemplate = "/api/v1/linear-motors/{0}";
    private const string CurrentMeasuringUnitByIdTemplate = "/api/v1/current-measuring-units/{0}";
    private const string TiltMeasuringUnitByIdTemplate = "/api/v1/tilt-measuring-units/{0}";
    private const string SoCDeviceByIdTemplate = "/api/v1/soc-devices/{0}";

    internal static string InstallationSiteById(int installationSiteId) =>
        string.Format(CultureInfo.InvariantCulture, InstallationSiteByIdTemplate, installationSiteId);

    internal static string SolarPanelById(int solarPanelId) =>
        string.Format(CultureInfo.InvariantCulture, SolarPanelByIdTemplate, solarPanelId);

    internal static string LinearMotorById(int linearMotorId) =>
        string.Format(CultureInfo.InvariantCulture, LinearMotorByIdTemplate, linearMotorId);

    internal static string CurrentMeasuringUnitById(int currentMeasuringUnitId) =>
        string.Format(CultureInfo.InvariantCulture, CurrentMeasuringUnitByIdTemplate, currentMeasuringUnitId);

    internal static string TiltMeasuringUnitById(int tiltMeasuringUnitId) =>
        string.Format(CultureInfo.InvariantCulture, TiltMeasuringUnitByIdTemplate, tiltMeasuringUnitId);

    internal static string SoCDeviceById(int soCDeviceId) =>
        string.Format(CultureInfo.InvariantCulture, SoCDeviceByIdTemplate, soCDeviceId);
}
