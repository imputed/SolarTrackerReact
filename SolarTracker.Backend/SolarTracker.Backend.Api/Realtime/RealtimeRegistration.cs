using SolarTracker.SoCContracts.Api;

namespace SolarTracker.Api.Realtime;

internal static class RealtimeRegistration
{
    internal static WebApplication MapSolarTrackerRealtimeEndpoints(this WebApplication app)
    {
        app.MapHub<SoCInterfaceHub>(SoCApiRouteCatalog.SoCInterfaceHubPath);
        return app;
    }
}
