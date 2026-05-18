using SolarTracker.Api.Endpoints.HardwareTypes;
using SolarTracker.Api.Endpoints.InstallationSites;
using SolarTracker.Api.Endpoints.PanelInstrumentationCaptureScheduleConfiguration;
using SolarTracker.Api.Endpoints.PanelInstrumentationSamples;
using SolarTracker.Api.Endpoints.SoCDevicePairings;
using SolarTracker.Api.Endpoints.SoCDevices;
using SolarTracker.Api.Endpoints.SolarOptimizationScheduleConfiguration;
using SolarTracker.Api.Endpoints.SolarPanels;
using SolarTracker.Api.Endpoints.SolarTrackingConfiguration;

namespace SolarTracker.Api.Endpoints;

internal static class ApiEndpointRegistration
{
    internal static WebApplication MapSolarTrackerApiEndpoints(this WebApplication app)
    {
        app.MapInstallationSiteEndpoints();
        app.MapHardwareTypeEndpoints();
        app.MapSolarPanelEndpoints();
        app.MapSolarTrackingConfigurationEndpoints();
        app.MapSolarOptimizationScheduleConfigurationEndpoints();
        app.MapSoCDeviceEndpoints();
        app.MapSoCDevicePairingEndpoints();
        app.MapPanelInstrumentationSampleEndpoints();
        app.MapPanelInstrumentationCaptureScheduleConfigurationEndpoints();
        return app;
    }
}
