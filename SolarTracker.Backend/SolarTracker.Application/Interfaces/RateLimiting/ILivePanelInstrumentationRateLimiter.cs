using SolarTracker.Application.RateLimiting;

namespace SolarTracker.Application.Interfaces.RateLimiting;

public interface ILivePanelInstrumentationRateLimiter
{
    LivePanelInstrumentationRateLimitLease TryAcquire(int solarPanelId);
}
