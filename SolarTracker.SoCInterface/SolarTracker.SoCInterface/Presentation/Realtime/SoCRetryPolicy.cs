using Microsoft.AspNetCore.SignalR.Client;

namespace SolarTracker.SoCInterface.Presentation.Realtime;

internal sealed class SoCRetryPolicy : IRetryPolicy
{
    public TimeSpan? NextRetryDelay(RetryContext retryContext) =>
        retryContext.PreviousRetryCount < SoCHubConnectionConstants.MaxRetryAttempts
            ? SoCHubConnectionConstants.GetRetryDelay((int)retryContext.PreviousRetryCount)
            : null;
}
