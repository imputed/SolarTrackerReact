using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;
using Moq;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.SoCInterface.Tests.Application.Pairing;

public sealed class PairingFlowTransportFailureUnitTests
{
    [Fact]
    public async Task RunAsync_ThrowsBackendUnreachableAndLogsCritical_AfterMaxConsecutiveTransportFailures()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        client
            .Setup(c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("Connection refused"));

        Mock<IDeviceTokenStore> store = new();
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
        BackendUnreachableException ex = await Assert.ThrowsAsync<BackendUnreachableException>(
            () => PairingFlowUnitTestSupport.DriveUntilCompleted(run, timeProvider));

        Assert.Equal(PairingFlowUnitTestSupport.MaxConsecutiveTransportFailures, ex.Attempts);
        client.Verify(
            c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()),
            Times.Exactly(PairingFlowUnitTestSupport.MaxConsecutiveTransportFailures));
        PairingFlowUnitTestSupport.VerifyLogged(
            logger,
            LogLevel.Error,
            expectedEventId: 3049,
            Times.Exactly(PairingFlowUnitTestSupport.MaxConsecutiveTransportFailures - 1));
        PairingFlowUnitTestSupport.VerifyLogged(logger, LogLevel.Critical, expectedEventId: 3050, Times.Once());
        store.Verify(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
