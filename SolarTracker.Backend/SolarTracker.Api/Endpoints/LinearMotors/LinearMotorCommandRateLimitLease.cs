namespace SolarTracker.Api.Endpoints.LinearMotors;

internal readonly record struct LinearMotorCommandRateLimitLease(bool IsAcquired, TimeSpan RetryAfter)
{
    internal static LinearMotorCommandRateLimitLease Acquired() => new(true, TimeSpan.Zero);

    internal static LinearMotorCommandRateLimitLease Rejected(TimeSpan retryAfter) => new(false, retryAfter);
}
