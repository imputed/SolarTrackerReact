using SolarTracker.Application.Authentication;
using SolarTracker.Application.Enums;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class SoCDevicePairingServiceStartUnitTests
{
    [Fact]
    public async Task StartAsync_ShouldIssueDeviceAndUserCodesAndStorePendingPairing_WhenInvoked()
    {
        SoCDevicePairingServiceFixture fixture = new();

        PairingStartResponseDto response = await fixture.StartAsync();

        Assert.False(string.IsNullOrWhiteSpace(response.DeviceCode));
        Assert.False(string.IsNullOrWhiteSpace(response.UserCode));
        Assert.False(string.IsNullOrWhiteSpace(response.FormattedUserCode));
        Assert.True(response.IntervalSeconds > 0);
        Assert.True(response.ExpiresInSeconds > 0);

        SoCDevicePairing? stored = fixture.Store.FindByDeviceCode(response.DeviceCode);
        Assert.NotNull(stored);
        Assert.Equal(SoCDevicePairingStatus.Pending, stored!.Status);
        Assert.Equal(response.UserCode, stored.UserCode);
        Assert.Equal(SoCDevicePairingServiceFixture.Now, stored.CreatedAt);
        Assert.Equal(SoCDevicePairingServiceFixture.Now.AddSeconds(response.ExpiresInSeconds), stored.ExpiresAt);
    }
}
