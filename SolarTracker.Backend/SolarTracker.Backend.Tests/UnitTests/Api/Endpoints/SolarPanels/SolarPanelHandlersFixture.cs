using SolarTracker.Application.Interfaces.RateLimiting;
using SolarTracker.Application.RateLimiting;

namespace SolarTracker.Tests.UnitTests.Api.Endpoints.SolarPanels;

internal sealed class SolarPanelHandlersFixture
{
    internal sealed class FixedRateLimiter(LivePanelInstrumentationRateLimitLease result)
        : ILivePanelInstrumentationRateLimiter
    {
        public LivePanelInstrumentationRateLimitLease TryAcquire(int solarPanelId) => result;
    }
}
