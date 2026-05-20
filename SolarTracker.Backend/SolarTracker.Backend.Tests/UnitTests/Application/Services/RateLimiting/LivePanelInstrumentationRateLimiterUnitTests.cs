using SolarTracker.Application.RateLimiting;
using SolarTracker.Application.Services.RateLimiting;

namespace SolarTracker.Tests.UnitTests.Application.Services.RateLimiting;

public sealed class LivePanelInstrumentationRateLimiterUnitTests
{
    [Fact]
    public void TryAcquire_ShouldRejectSamePanel_WhenCalledWithinOneSecond()
    {
        AdvanceableTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 18, 12, 0, 0, TimeSpan.Zero));
        LivePanelInstrumentationRateLimiter sut = new(timeProvider);

        LivePanelInstrumentationRateLimitLease first = sut.TryAcquire(7);
        LivePanelInstrumentationRateLimitLease second = sut.TryAcquire(7);

        Assert.True(first.IsAcquired);
        Assert.False(second.IsAcquired);
        Assert.Equal(TimeSpan.FromSeconds(1), second.RetryAfter);
    }

    [Fact]
    public void TryAcquire_ShouldAllowSamePanel_AfterOneSecond()
    {
        AdvanceableTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 18, 12, 0, 0, TimeSpan.Zero));
        LivePanelInstrumentationRateLimiter sut = new(timeProvider);

        sut.TryAcquire(7);
        timeProvider.Advance(TimeSpan.FromSeconds(1));
        LivePanelInstrumentationRateLimitLease result = sut.TryAcquire(7);

        Assert.True(result.IsAcquired);
    }

    [Fact]
    public void TryAcquire_ShouldTrackPanelsIndependently()
    {
        AdvanceableTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 18, 12, 0, 0, TimeSpan.Zero));
        LivePanelInstrumentationRateLimiter sut = new(timeProvider);

        LivePanelInstrumentationRateLimitLease first = sut.TryAcquire(7);
        LivePanelInstrumentationRateLimitLease second = sut.TryAcquire(8);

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
