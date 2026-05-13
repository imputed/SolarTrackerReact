using SolarTracker.Application.Realtime;

namespace SolarTracker.Api.Realtime;

internal static class RealtimeRegistration
{
    internal static WebApplication MapSolarTrackerRealtimeEndpoints(this WebApplication app)
    {
        app.MapHub<SoCInterfaceHub>(SoCInterfaceHubMethods.HubPath);
        return app;
    }
}
