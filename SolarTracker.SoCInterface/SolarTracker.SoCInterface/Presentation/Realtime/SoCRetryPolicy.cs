using Microsoft.AspNetCore.SignalR.Client;

namespace SolarTracker.SoCInterface.Presentation.Realtime;

internal sealed class SoCRetryPolicy(IReadOnlyList<TimeSpan> delays) : IRetryPolicy
{
    private static readonly TimeSpan CappedDelay = TimeSpan.FromSeconds(30);

    public TimeSpan? NextRetryDelay(RetryContext retryContext) =>
        retryContext.PreviousRetryCount < delays.Count
            ? delays[(int)retryContext.PreviousRetryCount]
            : CappedDelay;
}
