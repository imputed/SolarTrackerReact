using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Options;
using SolarTracker.Application.Realtime;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Presentation.Configuration;

namespace SolarTracker.SoCInterface.Presentation.Realtime;

internal sealed class SoCHubConnectionFactory(
    IOptions<SoCInterfaceClientOptions> options,
    DeviceTokenHolder tokenHolder,
    ILoggerFactory loggerFactory)
{
    internal HubConnection Create()
    {
        SoCInterfaceClientOptions value = options.Value;
        string hubUrl = $"{value.BackendUrl.TrimEnd('/')}{SoCInterfaceHubMethods.HubPath}";

        return new HubConnectionBuilder()
            .WithUrl(hubUrl, httpOptions =>
            {
                httpOptions.AccessTokenProvider = () => Task.FromResult<string?>(tokenHolder.Current);
            })
            .WithAutomaticReconnect(new SoCRetryPolicy(SoCHubConnectionConstants.ReconnectDelays))
            .ConfigureLogging(builder =>
            {
                builder.AddProvider(new PassThroughLoggerProvider(loggerFactory));
            })
            .Build();
    }
}
