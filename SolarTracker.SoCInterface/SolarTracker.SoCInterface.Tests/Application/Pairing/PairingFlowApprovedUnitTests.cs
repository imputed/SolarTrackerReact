using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.SoCInterface.Tests.Application.Pairing;

public sealed class PairingFlowApprovedUnitTests
{
    [Fact]
    public async Task RunAsync_PersistsTokenAndUpdatesHolder_WhenPollReturnsApproved()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        client
            .Setup(c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(PairingFlowUnitTestSupport.BuildStartResponse());
        client
            .Setup(c => c.PollAsync("device-code", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PairingPollResultDto(PairingTokenStatus.Approved, "issued-token", []));

        Mock<IDeviceTokenStore> store = new();
        store
            .Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);
        DeviceTokenHolder holder = new();

        PairingFlow flow = new(
            client.Object,
            PairingFlowUnitTestSupport.BuildPassingHardwareTypeCatalogValidator().Object,
            PairingFlowUnitTestSupport.BuildOptions(),
            store.Object,
            holder,
            timeProvider,
            NullLogger<PairingFlow>.Instance);

        Task run = flow.RunAsync(CancellationToken.None);
        await PairingFlowUnitTestSupport.DriveUntilCompleted(run, timeProvider);

        Assert.Equal("issued-token", holder.Current);
        store.Verify(s => s.SaveAsync("issued-token", It.IsAny<CancellationToken>()), Times.Once);
    }
}
