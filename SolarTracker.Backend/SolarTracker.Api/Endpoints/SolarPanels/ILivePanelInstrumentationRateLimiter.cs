namespace SolarTracker.Api.Endpoints.SolarPanels;

internal interface ILivePanelInstrumentationRateLimiter
{
    LivePanelInstrumentationRateLimitLease TryAcquire(int solarPanelId);
}
