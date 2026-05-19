using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;
using Moq;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Application.HardwareTypes;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.SoCInterface.Tests.Application.Pairing;

public sealed class PairingFlowHardwareCatalogUnitTests
{
    [Fact]
    public async Task RunAsync_ThrowsAndDoesNotStartPairing_WhenConfiguredHardwareTypeIsMissingFromBackendCatalog()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        Mock<IHardwareTypeCatalogValidator> hardwareTypeCatalogValidator = new();
        hardwareTypeCatalogValidator
            .Setup(v => v.ValidateAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HardwareTypeCatalogValidationException(["UNKNOWN"]));

        Mock<IDeviceTokenStore> store = new();
        DeviceTokenHolder holder = new();
        Mock<ILogger<PairingFlow>> logger = new();
        logger.Setup(x => x.IsEnabled(It.IsAny<LogLevel>())).Returns(true);

        PairingFlow flow = new(
            client.Object,
            hardwareTypeCatalogValidator.Object,
            PairingFlowUnitTestSupport.BuildOptions(),
            store.Object,
            holder,
            timeProvider,
            logger.Object);

        Task run = flow.RunAsync(CancellationToken.None);

        await Assert.ThrowsAsync<HardwareTypeCatalogValidationException>(() => run);
        client.Verify(
            c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()),
            Times.Never);
        store.Verify(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        PairingFlowUnitTestSupport.VerifyLogged(logger, LogLevel.Critical, expectedEventId: 3051, Times.Once());
    }
}
