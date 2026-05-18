namespace SolarTracker.SoCInterface.Presentation.Realtime;

internal interface ISoCHubConnection : IAsyncDisposable
{
    event Func<Exception?, Task>? Reconnecting;

    event Func<string?, Task>? Reconnected;

    event Func<Exception?, Task>? Closed;

    Task StartAsync(CancellationToken cancellationToken);

    Task StopAsync(CancellationToken cancellationToken);

    IDisposable[] BindWith(SoCHubMethodBindings bindings, CancellationToken stoppingToken);
}
