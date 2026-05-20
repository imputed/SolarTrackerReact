using SolarTracker.Application.RateLimiting;

namespace SolarTracker.Application.Interfaces.RateLimiting;

public interface ILinearMotorCommandRateLimiter
{
    LinearMotorCommandRateLimitLease TryAcquire(int solarPanelId);
}
