using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCInterface.Presentation;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCInterface.Presentation.Console;
using SolarTracker.SoCInterface.Presentation.Realtime;
using SolarTracker.SoCInterface.Tests.Presentation.Console;

namespace SolarTracker.SoCInterface.Tests.Presentation;

public sealed class SoCInterfaceWorkerUnitTests
{
    [Fact]
    public async Task ExecuteAsync_StopsApplication_AfterInitialConnectRetriesAreExhausted()
    {
        FakeSoCHubConnection connection = new(startException: new HttpRequestException("Connection refused"));
        TaskCompletionSource stopRequested = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Mock<IHostApplicationLifetime> lifetime = new();
        lifetime
            .Setup(l => l.StopApplication())
            .Callback(() => stopRequested.TrySetResult());

        SoCInterfaceWorker sut = BuildWorker(connection, lifetime.Object, new ImmediateTimeProvider());

        await sut.StartAsync(CancellationToken.None);
        await stopRequested.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await sut.StopAsync(CancellationToken.None);

        Assert.Equal(SoCHubConnectionConstants.MaxRetryAttempts, connection.StartCalls);
        lifetime.Verify(l => l.StopApplication(), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_StopsApplication_WhenHubClosedAfterReconnectRetriesAreExhausted()
    {
        FakeSoCHubConnection connection = new();
        TaskCompletionSource stopRequested = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Mock<IHostApplicationLifetime> lifetime = new();
        lifetime
            .Setup(l => l.StopApplication())
            .Callback(() => stopRequested.TrySetResult());

        SoCInterfaceWorker sut = BuildWorker(connection, lifetime.Object, TimeProvider.System);

        await sut.StartAsync(CancellationToken.None);
        await connection.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await connection.RaiseClosedAsync(new TimeoutException("Reconnect attempts exhausted"));
        await stopRequested.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await sut.StopAsync(CancellationToken.None);

        Assert.Equal(1, connection.StartCalls);
        lifetime.Verify(l => l.StopApplication(), Times.Once);
    }

    private static SoCInterfaceWorker BuildWorker(
        FakeSoCHubConnection connection,
        IHostApplicationLifetime lifetime,
        TimeProvider timeProvider)
    {
        return new SoCInterfaceWorker(
            new FakeSoCHubConnectionFactory(connection),
            null!,
            new FakeSoCPairingFlow(),
            new StartupConsoleMenu(new ScriptedConsoleIO(["1"])),
            null!,
            lifetime,
            Options.Create(new SoCInterfaceClientOptions { BackendUrl = "http://localhost:8081" }),
            timeProvider,
            NullLogger<SoCInterfaceWorker>.Instance);
    }

    private sealed class FakeSoCHubConnectionFactory(FakeSoCHubConnection connection) : ISoCHubConnectionFactory
    {
        public ISoCHubConnection Create() =>
            connection;
    }

    private sealed class FakeSoCPairingFlow : ISoCPairingFlow
    {
        public Task RunAsync(CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }

    private sealed class FakeSoCHubConnection(Exception? startException = null) : ISoCHubConnection
    {
        public event Func<Exception?, Task>? Reconnecting;

        public event Func<string?, Task>? Reconnected;

        public event Func<Exception?, Task>? Closed;

        public TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public int StartCalls { get; private set; }

        public int StopCalls { get; private set; }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            StartCalls++;

            if (startException is not null)
                throw startException;

            Started.TrySetResult();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            StopCalls++;
            return Task.CompletedTask;
        }

        public IDisposable[] BindWith(SoCHubMethodBindings bindings, CancellationToken stoppingToken) =>
            [];

        public async Task RaiseClosedAsync(Exception? exception)
        {
            if (Closed is not null)
                await Closed(exception).ConfigureAwait(false);
        }

        public ValueTask DisposeAsync() =>
            ValueTask.CompletedTask;

        public async Task RaiseReconnectingAsync(Exception? exception)
        {
            if (Reconnecting is not null)
                await Reconnecting(exception).ConfigureAwait(false);
        }

        public async Task RaiseReconnectedAsync(string? connectionId)
        {
            if (Reconnected is not null)
                await Reconnected(connectionId).ConfigureAwait(false);
        }
    }

    private sealed class ImmediateTimeProvider : TimeProvider
    {
        public override ITimer CreateTimer(
            TimerCallback callback,
            object? state,
            TimeSpan dueTime,
            TimeSpan period)
        {
            ThreadPool.QueueUserWorkItem(_ => callback(state));
            return new ImmediateTimer();
        }
    }

    private sealed class ImmediateTimer : ITimer
    {
        public bool Change(TimeSpan dueTime, TimeSpan period) =>
            true;

        public void Dispose()
        {
        }

        public ValueTask DisposeAsync() =>
            ValueTask.CompletedTask;
    }
}
