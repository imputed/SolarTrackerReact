using System.Collections.Concurrent;
using SolarTracker.Application.Interfaces.RateLimiting;
using SolarTracker.Application.RateLimiting;

namespace SolarTracker.Application.Services.RateLimiting;

public sealed class LivePanelInstrumentationRateLimiter(TimeProvider timeProvider) : ILivePanelInstrumentationRateLimiter
{
    private static readonly TimeSpan Window = TimeSpan.FromSeconds(1);
    private readonly ConcurrentDictionary<int, DateTimeOffset> lastAcquiredAtByPanelId = new();

    public LivePanelInstrumentationRateLimitLease TryAcquire(int solarPanelId)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();

        while (true)
        {
            if (!lastAcquiredAtByPanelId.TryGetValue(solarPanelId, out DateTimeOffset lastAcquiredAt))
            {
                if (lastAcquiredAtByPanelId.TryAdd(solarPanelId, now))
                    return LivePanelInstrumentationRateLimitLease.Acquired();

                continue;
            }

            DateTimeOffset nextAllowedAt = lastAcquiredAt.Add(Window);
            if (now < nextAllowedAt)
                return LivePanelInstrumentationRateLimitLease.Rejected(nextAllowedAt - now);

            if (lastAcquiredAtByPanelId.TryUpdate(solarPanelId, now, lastAcquiredAt))
                return LivePanelInstrumentationRateLimitLease.Acquired();
        }
    }
}
