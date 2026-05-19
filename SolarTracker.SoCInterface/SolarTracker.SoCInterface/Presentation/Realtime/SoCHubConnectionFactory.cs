using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCContracts.Api;

namespace SolarTracker.SoCInterface.Presentation.Realtime;

internal sealed class SoCHubConnectionFactory(
    IOptions<SoCInterfaceClientOptions> options,
    DeviceTokenHolder tokenHolder,
    ILoggerFactory loggerFactory) : ISoCHubConnectionFactory
{
    public ISoCHubConnection Create()
    {
        SoCInterfaceClientOptions value = options.Value;
        string hubUrl = $"{value.BackendUrl.TrimEnd('/')}{SoCApiRouteCatalog.SoCInterfaceHubPath}";

        HubConnection connection = new HubConnectionBuilder()
            .WithUrl(hubUrl, httpOptions =>
            {
                httpOptions.AccessTokenProvider = () => Task.FromResult<string?>(tokenHolder.Current);
            })
            .WithAutomaticReconnect(new SoCRetryPolicy())
            .ConfigureLogging(builder =>
            {
                builder.AddProvider(new PassThroughLoggerProvider(loggerFactory));
            })
            .Build();

        return new SignalRSoCHubConnection(connection);
    }
}
