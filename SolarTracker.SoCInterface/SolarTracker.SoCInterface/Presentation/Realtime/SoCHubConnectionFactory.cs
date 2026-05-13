using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SolarTracker.Application.Realtime;
using SolarTracker.SoCInterface.Presentation.Configuration;

namespace SolarTracker.SoCInterface.Presentation.Realtime;

/// <summary>
/// Builds the singleton <see cref="HubConnection"/> used by the SoC worker.
/// The token is supplied via <see cref="HttpConnectionOptions.AccessTokenProvider"/>
/// so that re-authentication after a reconnect picks up rotated tokens.
/// </summary>
internal sealed class SoCHubConnectionFactory(
    IOptions<SoCInterfaceClientOptions> options,
    ILoggerFactory loggerFactory)
{
    private static readonly TimeSpan[] ReconnectDelays =
    {
        TimeSpan.Zero,
        TimeSpan.FromSeconds(2),
        TimeSpan.FromSeconds(5),
        TimeSpan.FromSeconds(10),
        TimeSpan.FromSeconds(30),
    };

    internal HubConnection Create()
    {
        SoCInterfaceClientOptions value = options.Value;
        string hubUrl = $"{value.BackendUrl.TrimEnd('/')}{SoCInterfaceHubMethods.HubPath}";
        string token = value.DeviceToken;

        return new HubConnectionBuilder()
            .WithUrl(hubUrl, httpOptions =>
            {
                httpOptions.AccessTokenProvider = () => Task.FromResult<string?>(token);
            })
            .WithAutomaticReconnect(new SoCRetryPolicy(ReconnectDelays))
            .ConfigureLogging(builder =>
            {
                builder.AddProvider(new PassThroughLoggerProvider(loggerFactory));
            })
            .Build();
    }

    private sealed class SoCRetryPolicy(IReadOnlyList<TimeSpan> delays) : IRetryPolicy
    {
        private static readonly TimeSpan CappedDelay = TimeSpan.FromSeconds(30);

        public TimeSpan? NextRetryDelay(RetryContext retryContext) =>
            retryContext.PreviousRetryCount < delays.Count
                ? delays[(int)retryContext.PreviousRetryCount]
                : CappedDelay;
    }

    private sealed class PassThroughLoggerProvider(ILoggerFactory loggerFactory) : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName) => loggerFactory.CreateLogger(categoryName);
        public void Dispose() { }
    }
}
