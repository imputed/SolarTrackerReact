using SolarTracker.Application.RateLimiting;
using SolarTracker.Application.Services.RateLimiting;

namespace SolarTracker.Tests.UnitTests.Application.Services.RateLimiting;

public sealed class LinearMotorCommandRateLimiterUnitTests
{
    [Fact]
    public void TryAcquire_ShouldRejectSamePanel_WhenCalledWithinOneSecond()
    {
        AdvanceableTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 18, 12, 0, 0, TimeSpan.Zero));
        LinearMotorCommandRateLimiter sut = new(timeProvider);

        LinearMotorCommandRateLimitLease first = sut.TryAcquire(7);
        LinearMotorCommandRateLimitLease second = sut.TryAcquire(7);

        Assert.True(first.IsAcquired);
        Assert.False(second.IsAcquired);
        Assert.Equal(TimeSpan.FromSeconds(1), second.RetryAfter);
    }

    [Fact]
    public void TryAcquire_ShouldAllowSamePanel_AfterOneSecond()
    {
        AdvanceableTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 18, 12, 0, 0, TimeSpan.Zero));
        LinearMotorCommandRateLimiter sut = new(timeProvider);

        sut.TryAcquire(7);
        timeProvider.Advance(TimeSpan.FromSeconds(1));
        LinearMotorCommandRateLimitLease result = sut.TryAcquire(7);

        Assert.True(result.IsAcquired);
    }

    [Fact]
    public void TryAcquire_ShouldTrackPanelsIndependently()
    {
        AdvanceableTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 18, 12, 0, 0, TimeSpan.Zero));
        LinearMotorCommandRateLimiter sut = new(timeProvider);

        LinearMotorCommandRateLimitLease first = sut.TryAcquire(7);
        LinearMotorCommandRateLimitLease second = sut.TryAcquire(8);

        Assert.True(first.IsAcquired);
        Assert.True(second.IsAcquired);
    }

    private sealed class AdvanceableTimeProvider(DateTimeOffset start) : TimeProvider
    {
        private DateTimeOffset now = start;

        public override DateTimeOffset GetUtcNow() => now;

        internal void Advance(TimeSpan value)
        {
            now = now.Add(value);
        }
    }
}
