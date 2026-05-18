using Microsoft.AspNetCore.SignalR.Client;

namespace SolarTracker.SoCInterface.Presentation.Realtime;

internal sealed class SignalRSoCHubConnection(HubConnection connection) : ISoCHubConnection
{
    public event Func<Exception?, Task>? Reconnecting
    {
        add => connection.Reconnecting += value;
        remove => connection.Reconnecting -= value;
    }

    public event Func<string?, Task>? Reconnected
    {
        add => connection.Reconnected += value;
        remove => connection.Reconnected -= value;
    }

    public event Func<Exception?, Task>? Closed
    {
        add => connection.Closed += value;
        remove => connection.Closed -= value;
    }

    public Task StartAsync(CancellationToken cancellationToken) =>
        connection.StartAsync(cancellationToken);

    public Task StopAsync(CancellationToken cancellationToken) =>
        connection.StopAsync(cancellationToken);

    public IDisposable[] BindWith(SoCHubMethodBindings bindings, CancellationToken stoppingToken) =>
        bindings.BindTo(connection, stoppingToken);

    public ValueTask DisposeAsync() =>
        connection.DisposeAsync();
}
