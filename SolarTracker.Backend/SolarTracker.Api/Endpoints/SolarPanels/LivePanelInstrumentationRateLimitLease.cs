namespace SolarTracker.Api.Endpoints.SolarPanels;

internal readonly record struct LivePanelInstrumentationRateLimitLease(
    bool IsAcquired,
    TimeSpan RetryAfter)
{
    internal static LivePanelInstrumentationRateLimitLease Acquired() => new(true, TimeSpan.Zero);

    internal static LivePanelInstrumentationRateLimitLease Rejected(TimeSpan retryAfter) => new(false, retryAfter);
}
