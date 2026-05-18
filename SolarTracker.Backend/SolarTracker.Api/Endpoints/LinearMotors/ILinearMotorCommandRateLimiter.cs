namespace SolarTracker.Api.Endpoints.LinearMotors;

internal interface ILinearMotorCommandRateLimiter
{
    LinearMotorCommandRateLimitLease TryAcquire(int linearMotorId);
}
