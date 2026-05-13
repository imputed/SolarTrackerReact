using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using SolarTracker.Application.Dtos.SoCDevicePairing;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Application.Pairing;

namespace SolarTracker.SoCInterface.Tests.Application.Pairing;

public sealed class PairingFlowUnitTests
{
    private const int IntervalSeconds = 5;
    private const int ExpiresInSeconds = 60;
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(IntervalSeconds);

    [Fact]
    public async Task RunAsync_PersistsTokenAndUpdatesHolder_WhenPollReturnsApproved()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        client
            .Setup(c => c.StartAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(BuildStartResponse());
        client
            .Setup(c => c.PollAsync("device-code", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PairingPollResultDto(PairingTokenStatus.Approved, "issued-token"));

        Mock<IDeviceTokenStore> store = new();
        store
            .Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);
        DeviceTokenHolder holder = new();

        PairingFlow flow = new(
            client.Object,
            store.Object,
            holder,
            timeProvider,
            NullLogger<PairingFlow>.Instance);

        Task run = flow.RunAsync(CancellationToken.None);
        await DriveUntilCompleted(run, timeProvider);

        Assert.Equal("issued-token", holder.Current);
        store.Verify(s => s.SaveAsync("issued-token", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RunAsync_RestartsLoop_WhenPollReturnsDenied()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        client
            .SetupSequence(c => c.StartAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(BuildStartResponse("device-1", "USERCODE"))
            .ReturnsAsync(BuildStartResponse("device-2", "USERCODE2"));
        client
            .Setup(c => c.PollAsync("device-1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PairingPollResultDto(PairingTokenStatus.Denied, null));
        client
            .Setup(c => c.PollAsync("device-2", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PairingPollResultDto(PairingTokenStatus.Approved, "issued-token"));

        Mock<IDeviceTokenStore> store = new();
        store
            .Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);
        DeviceTokenHolder holder = new();

        PairingFlow flow = new(
            client.Object,
            store.Object,
            holder,
            timeProvider,
            NullLogger<PairingFlow>.Instance);

        Task run = flow.RunAsync(CancellationToken.None);
        await DriveUntilCompleted(run, timeProvider);

        Assert.Equal("issued-token", holder.Current);
        client.Verify(c => c.StartAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task RunAsync_BacksOffAndRetries_WhenStartThrows()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        client
            .SetupSequence(c => c.StartAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("backend unreachable"))
            .ReturnsAsync(BuildStartResponse());
        client
            .Setup(c => c.PollAsync("device-code", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PairingPollResultDto(PairingTokenStatus.Approved, "issued-token"));

        Mock<IDeviceTokenStore> store = new();
        store
            .Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);
        DeviceTokenHolder holder = new();

        PairingFlow flow = new(
            client.Object,
            store.Object,
            holder,
            timeProvider,
            NullLogger<PairingFlow>.Instance);

        Task run = flow.RunAsync(CancellationToken.None);
        await DriveUntilCompleted(run, timeProvider);

        Assert.Equal("issued-token", holder.Current);
        client.Verify(c => c.StartAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    private static PairingStartResponseDto BuildStartResponse(
        string deviceCode = "device-code",
        string userCode = "USERCODE") =>
        new(
            deviceCode,
            userCode,
            userCode,
            "/pairings",
            IntervalSeconds,
            ExpiresInSeconds);

    private static async Task DriveUntilCompleted(Task task, FakeTimeProvider timeProvider)
    {
        for (int i = 0; i < 200; i++)
        {
            if (task.IsCompleted)
                break;

            await Task.Yield();
            timeProvider.Advance(Interval);
        }

        await task.WaitAsync(TimeSpan.FromSeconds(5));
    }
}
