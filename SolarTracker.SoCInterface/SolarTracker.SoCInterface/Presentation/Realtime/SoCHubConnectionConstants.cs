namespace SolarTracker.SoCInterface.Presentation.Realtime;

internal static class SoCHubConnectionConstants
{
    internal const int MaxRetryAttempts = 10;

    public static TimeSpan[] ReconnectDelays => Periods.Value;

    private static readonly Lazy<TimeSpan[]> Periods = new(() =>
        Enumerable.Range(0, MaxRetryAttempts)
            .Select(static retryCount => GetRetryDelay(retryCount))
            .ToArray());

    internal static TimeSpan GetRetryDelay(int retryCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(retryCount);

        double seconds = Math.Pow(2, retryCount);
        return TimeSpan.FromSeconds(Math.Min(seconds, 30));
    }
}
