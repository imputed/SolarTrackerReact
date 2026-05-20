using System.Collections.Concurrent;
using SolarTracker.Application.Interfaces.RateLimiting;
using SolarTracker.Application.RateLimiting;

namespace SolarTracker.Application.Services.RateLimiting;

public sealed class LinearMotorCommandRateLimiter(TimeProvider timeProvider) : ILinearMotorCommandRateLimiter
{
    private static readonly TimeSpan Window = TimeSpan.FromSeconds(1);
    private readonly ConcurrentDictionary<int, DateTimeOffset> lastAcquiredAtByPanelId = new();

    public LinearMotorCommandRateLimitLease TryAcquire(int solarPanelId)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();

        while (true)
        {
            if (!lastAcquiredAtByPanelId.TryGetValue(solarPanelId, out DateTimeOffset lastAcquiredAt))
            {
                if (lastAcquiredAtByPanelId.TryAdd(solarPanelId, now))
                    return LinearMotorCommandRateLimitLease.Acquired();

                continue;
            }

            DateTimeOffset nextAllowedAt = lastAcquiredAt.Add(Window);
            if (now < nextAllowedAt)
                return LinearMotorCommandRateLimitLease.Rejected(nextAllowedAt - now);

            if (lastAcquiredAtByPanelId.TryUpdate(solarPanelId, now, lastAcquiredAt))
                return LinearMotorCommandRateLimitLease.Acquired();
        }
    }
}
