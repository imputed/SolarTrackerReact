using Microsoft.AspNetCore.SignalR.Client;
using SolarTracker.SoCInterface.Presentation.Realtime;

namespace SolarTracker.SoCInterface.Tests.Presentation.Realtime;

public sealed class SoCRetryPolicyUnitTests
{
    [Fact]
    public void NextRetryDelay_ReturnsBoundedExponentialDelays_ForConfiguredAttempts()
    {
        SoCRetryPolicy sut = new();
        TimeSpan[] expected =
        [
            TimeSpan.FromSeconds(1),
            TimeSpan.FromSeconds(2),
            TimeSpan.FromSeconds(4),
            TimeSpan.FromSeconds(8),
            TimeSpan.FromSeconds(16),
            TimeSpan.FromSeconds(30),
            TimeSpan.FromSeconds(30),
            TimeSpan.FromSeconds(30),
            TimeSpan.FromSeconds(30),
            TimeSpan.FromSeconds(30),
        ];

        TimeSpan?[] actual = Enumerable.Range(0, expected.Length)
            .Select(retryCount => sut.NextRetryDelay(new RetryContext { PreviousRetryCount = retryCount }))
            .ToArray();

        Assert.Equal(expected.Cast<TimeSpan?>(), actual);
    }

    [Fact]
    public void NextRetryDelay_ReturnsNull_WhenMaxAttemptsAreExhausted()
    {
        SoCRetryPolicy sut = new();

        TimeSpan? delay = sut.NextRetryDelay(new RetryContext
        {
            PreviousRetryCount = SoCHubConnectionConstants.MaxRetryAttempts,
        });

        Assert.Null(delay);
    }
}
