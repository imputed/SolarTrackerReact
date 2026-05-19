using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.SoCInterface.Tests.Application.Pairing;

public sealed class PairingFlowDeniedUnitTests
{
    [Fact]
    public async Task RunAsync_RestartsLoop_WhenPollReturnsDenied()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        client
            .SetupSequence(c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(PairingFlowUnitTestSupport.BuildStartResponse("device-1", "USERCODE"))
            .ReturnsAsync(PairingFlowUnitTestSupport.BuildStartResponse("device-2", "USERCODE2"));
        client
            .Setup(c => c.PollAsync("device-1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PairingPollResultDto(PairingTokenStatus.Denied, null, []));
        client
            .Setup(c => c.PollAsync("device-2", It.IsAny<CancellationToken>()))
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
        client.Verify(
            c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()),
            Times.Exactly(2));
    }
}
