namespace SolarTracker.Application.RateLimiting;

public readonly record struct LinearMotorCommandRateLimitLease(bool IsAcquired, TimeSpan RetryAfter)
{
    public static LinearMotorCommandRateLimitLease Acquired() => new(true, TimeSpan.Zero);

    public static LinearMotorCommandRateLimitLease Rejected(TimeSpan retryAfter) => new(false, retryAfter);
}
