using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.SoCInterface.Tests.Application.Pairing;

public sealed class PairingFlowTransportRetryUnitTests
{
    [Fact]
    public async Task RunAsync_LogsBackendUnreachableAndRetries_WhenStartThrowsHttpRequestException()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        client
            .SetupSequence(c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("Connection refused"))
            .ReturnsAsync(PairingFlowUnitTestSupport.BuildStartResponse());
        client
            .Setup(c => c.PollAsync("device-code", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PairingPollResultDto(PairingTokenStatus.Approved, "issued-token", []));

        Mock<IDeviceTokenStore> store = new();
        store
            .Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);
        DeviceTokenHolder holder = new();

        Mock<ILogger<PairingFlow>> logger = new();
        logger.Setup(x => x.IsEnabled(It.IsAny<LogLevel>())).Returns(true);

        PairingFlow flow = new(
            client.Object,
            PairingFlowUnitTestSupport.BuildPassingHardwareTypeCatalogValidator().Object,
            PairingFlowUnitTestSupport.BuildOptions(),
            store.Object,
            holder,
            timeProvider,
            logger.Object);

        Task run = flow.RunAsync(CancellationToken.None);
        await PairingFlowUnitTestSupport.DriveUntilCompleted(run, timeProvider);

        Assert.Equal("issued-token", holder.Current);
        client.Verify(
            c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()),
            Times.Exactly(2));
        PairingFlowUnitTestSupport.VerifyLogged(logger, LogLevel.Error, expectedEventId: 3049, Times.Once());
    }

    [Fact]
    public async Task RunAsync_LogsBackendUnreachableAndRetries_WhenStartThrowsTaskCanceledException()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        client
            .SetupSequence(c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TaskCanceledException("HTTP timeout"))
            .ReturnsAsync(PairingFlowUnitTestSupport.BuildStartResponse());
        client
            .Setup(c => c.PollAsync("device-code", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PairingPollResultDto(PairingTokenStatus.Approved, "issued-token", []));

        Mock<IDeviceTokenStore> store = new();
        store
            .Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);
        DeviceTokenHolder holder = new();

        Mock<ILogger<PairingFlow>> logger = new();
        logger.Setup(x => x.IsEnabled(It.IsAny<LogLevel>())).Returns(true);

        PairingFlow flow = new(
            client.Object,
            PairingFlowUnitTestSupport.BuildPassingHardwareTypeCatalogValidator().Object,
            PairingFlowUnitTestSupport.BuildOptions(),
            store.Object,
            holder,
            timeProvider,
            logger.Object);

        Task run = flow.RunAsync(CancellationToken.None);
        await PairingFlowUnitTestSupport.DriveUntilCompleted(run, timeProvider);

        Assert.Equal("issued-token", holder.Current);
        PairingFlowUnitTestSupport.VerifyLogged(logger, LogLevel.Error, expectedEventId: 3049, Times.Once());
    }
}
