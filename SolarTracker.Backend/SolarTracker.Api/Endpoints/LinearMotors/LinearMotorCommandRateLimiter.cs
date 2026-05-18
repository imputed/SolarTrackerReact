using System.Collections.Concurrent;

namespace SolarTracker.Api.Endpoints.LinearMotors;

internal sealed class LinearMotorCommandRateLimiter(TimeProvider timeProvider) : ILinearMotorCommandRateLimiter
{
    private static readonly TimeSpan Window = TimeSpan.FromSeconds(1);
    private readonly ConcurrentDictionary<int, DateTimeOffset> lastAcquiredAtByMotorId = new();

    public LinearMotorCommandRateLimitLease TryAcquire(int linearMotorId)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();

        while (true)
        {
            if (!lastAcquiredAtByMotorId.TryGetValue(linearMotorId, out DateTimeOffset lastAcquiredAt))
            {
                if (lastAcquiredAtByMotorId.TryAdd(linearMotorId, now))
                    return LinearMotorCommandRateLimitLease.Acquired();

                continue;
            }

            DateTimeOffset nextAllowedAt = lastAcquiredAt.Add(Window);
            if (now < nextAllowedAt)
                return LinearMotorCommandRateLimitLease.Rejected(nextAllowedAt - now);

            if (lastAcquiredAtByMotorId.TryUpdate(linearMotorId, now, lastAcquiredAt))
                return LinearMotorCommandRateLimitLease.Acquired();
        }
    }
}
