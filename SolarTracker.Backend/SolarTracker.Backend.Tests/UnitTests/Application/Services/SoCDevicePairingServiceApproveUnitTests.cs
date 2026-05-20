using Moq;
using SolarTracker.Application.Authentication;
using SolarTracker.Application.Enums;
using SolarTracker.Application.Results;
using SolarTracker.Domain.Entities;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class SoCDevicePairingServiceApproveUnitTests
{
    [Fact]
    public async Task ApproveAsync_ShouldPersistDeviceAndMarkPairingApproved_WhenPendingAndSiteFree()
    {
        SoCDevicePairingServiceFixture fixture = new();
        PairingStartResponseDto start = await fixture.StartAsync();
        fixture.SetupInstallationSite(7);
        fixture.SetupNoExistingDevice(7);
        fixture.CaptureAddedDeviceId(42);

        Result result = await fixture.Service.ApproveAsync(
            start.UserCode,
            new ApproveSoCDevicePairingDto(7, "rpi"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        SoCDevicePairing pairing = fixture.Store.FindByUserCode(start.UserCode)!;
        Assert.Equal(SoCDevicePairingStatus.Approved, pairing.Status);
        Assert.NotNull(pairing.IssuedPlaintextToken);
        Assert.Equal(42, pairing.IssuedDeviceId);
        fixture.DeviceRepository.Verify(
            x => x.AddAsync(It.Is<SoCDevice>(d => d.InstallationSiteId == 7 && d.Name == "rpi"), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ApproveAsync_ShouldReturnNotFound_WhenUserCodeIsUnknown()
    {
        SoCDevicePairingServiceFixture fixture = new();

        Result result = await fixture.Service.ApproveAsync(
            "UNKNOWN1",
            new ApproveSoCDevicePairingDto(7, "rpi"),
            CancellationToken.None);

        Assert.True(result.IsNotFound);
        fixture.DeviceRepository.Verify(
            x => x.AddAsync(It.IsAny<SoCDevice>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ApproveAsync_ShouldReturnNotFound_WhenInstallationSiteIsMissing()
    {
        SoCDevicePairingServiceFixture fixture = new();
        PairingStartResponseDto start = await fixture.StartAsync();
        fixture.SetupMissingInstallationSite(99);

        Result result = await fixture.Service.ApproveAsync(
            start.UserCode,
            new ApproveSoCDevicePairingDto(99, "rpi"),
            CancellationToken.None);

        Assert.True(result.IsNotFound);
        fixture.DeviceRepository.Verify(
            x => x.AddAsync(It.IsAny<SoCDevice>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ApproveAsync_ShouldFail_WhenInstallationSiteHasConnectedDevice()
    {
        SoCDevicePairingServiceFixture fixture = new();
        PairingStartResponseDto start = await fixture.StartAsync();
        fixture.SetupInstallationSite(7);
        fixture.SetupExistingDevice(7, existingDeviceId: 13, isConnected: true);

        Result result = await fixture.Service.ApproveAsync(
            start.UserCode,
            new ApproveSoCDevicePairingDto(7, "rpi"),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.False(result.IsNotFound);
        fixture.DeviceRepository.Verify(
            x => x.AddAsync(It.IsAny<SoCDevice>(), It.IsAny<CancellationToken>()),
            Times.Never);
        fixture.DeviceRepository.Verify(
            x => x.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ApproveAsync_ShouldReissueStaleDeviceToken_WhenInstallationSiteHasDisconnectedDevice()
    {
        SoCDevicePairingServiceFixture fixture = new();
        PairingStartResponseDto start = await fixture.StartAsync();
        fixture.SetupInstallationSite(7);
        fixture.SetupExistingDevice(7, existingDeviceId: 13, isConnected: false);
        fixture.SetupTokenReissue();

        Result result = await fixture.Service.ApproveAsync(
            start.UserCode,
            new ApproveSoCDevicePairingDto(7, "rpi-new"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        fixture.DeviceRepository.Verify(
            x => x.ReissueTokenAsync(
                13,
                "rpi-new",
                It.Is<string>(hash => hash.Length == SoCDeviceToken.HashHexLength),
                It.IsAny<CancellationToken>()),
            Times.Once);
        fixture.DeviceRepository.Verify(
            x => x.AddAsync(It.IsAny<SoCDevice>(), It.IsAny<CancellationToken>()),
            Times.Never);
        fixture.DeviceRepository.Verify(
            x => x.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never);
        SoCDevicePairing pairing = fixture.Store.FindByUserCode(start.UserCode)!;
        Assert.Equal(SoCDevicePairingStatus.Approved, pairing.Status);
        Assert.Equal(13, pairing.IssuedDeviceId);
    }

    [Fact]
    public async Task ApproveAsync_ShouldFail_WhenPairingIsAlreadyResolved()
    {
        SoCDevicePairingServiceFixture fixture = new();
        PairingStartResponseDto start = await fixture.StartAsync();
        fixture.Store.FindByUserCode(start.UserCode)!.Status = SoCDevicePairingStatus.Denied;

        Result result = await fixture.Service.ApproveAsync(
            start.UserCode,
            new ApproveSoCDevicePairingDto(7, "rpi"),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.False(result.IsNotFound);
    }
}
