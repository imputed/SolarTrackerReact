namespace SolarTracker.Application.RateLimiting;

public readonly record struct LivePanelInstrumentationRateLimitLease(
    bool IsAcquired,
    TimeSpan RetryAfter)
{
    public static LivePanelInstrumentationRateLimitLease Acquired() => new(true, TimeSpan.Zero);

    public static LivePanelInstrumentationRateLimitLease Rejected(TimeSpan retryAfter) => new(false, retryAfter);
}
