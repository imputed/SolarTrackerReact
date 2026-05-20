using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class SoCDevicePairingServiceListPendingUnitTests
{
    [Fact]
    public async Task ListPendingAsync_ShouldOnlyReturnPendingAndNotExpired()
    {
        SoCDevicePairingServiceFixture fixture = new();
        PairingStartResponseDto pending = await fixture.StartAsync();

        PairingStartResponseDto deniedStart = await fixture.StartAsync();
        await fixture.Service.DenyAsync(deniedStart.UserCode, CancellationToken.None);

        IReadOnlyList<PairingPendingDto> result = await fixture.Service.ListPendingAsync(CancellationToken.None);

        Assert.Single(result);
        Assert.Equal(pending.UserCode, result[0].UserCode);
    }

    [Fact]
    public async Task ListPendingAsync_ShouldIncludeMatchedDevice_WhenHardwareManifestMatchesDisconnectedDevice()
    {
        SoCDevicePairingServiceFixture fixture = new();
        PairingStartResponseDto pending = await fixture.StartAsync();
        fixture.SetupHardwareMatch(7);
        fixture.SetupInstallationSite(7);
        fixture.SetupExistingDevice(7, existingDeviceId: 13, isConnected: false);

        IReadOnlyList<PairingPendingDto> result = await fixture.Service.ListPendingAsync(CancellationToken.None);

        PairingPendingDto pairing = Assert.Single(result);
        Assert.Equal(pending.UserCode, pairing.UserCode);
        Assert.NotNull(pairing.MatchedDevice);
        Assert.Equal(13, pairing.MatchedDevice!.DeviceId);
        Assert.Equal(7, pairing.MatchedDevice.InstallationSiteId);
        Assert.Equal("Site", pairing.MatchedDevice.InstallationSiteName);
        Assert.Equal("previous", pairing.MatchedDevice.Name);
    }

    [Fact]
    public async Task ListPendingAsync_ShouldNotIncludeMatchedDevice_WhenMatchedDeviceIsConnected()
    {
        SoCDevicePairingServiceFixture fixture = new();
        await fixture.StartAsync();
        fixture.SetupHardwareMatch(7);
        fixture.SetupExistingDevice(7, existingDeviceId: 13, isConnected: true);

        IReadOnlyList<PairingPendingDto> result = await fixture.Service.ListPendingAsync(CancellationToken.None);

        PairingPendingDto pairing = Assert.Single(result);
        Assert.Null(pairing.MatchedDevice);
    }

    [Fact]
    public async Task ListPendingAsync_ShouldSweepExpiredPairings()
    {
        SoCDevicePairingServiceFixture fixture = new();
        PairingStartResponseDto start = await fixture.StartAsync();

        fixture.TimeProvider.Advance(TimeSpan.FromSeconds(start.ExpiresInSeconds + 1));

        IReadOnlyList<PairingPendingDto> result = await fixture.Service.ListPendingAsync(CancellationToken.None);

        Assert.Empty(result);
        Assert.Null(fixture.Store.FindByDeviceCode(start.DeviceCode));
    }
}
