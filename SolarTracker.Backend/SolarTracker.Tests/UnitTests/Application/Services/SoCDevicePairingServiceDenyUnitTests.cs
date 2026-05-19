using SolarTracker.Application.Authentication;
using SolarTracker.Application.Enums;
using SolarTracker.Application.Results;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class SoCDevicePairingServiceDenyUnitTests
{
    [Fact]
    public async Task DenyAsync_ShouldMarkPairingDenied_WhenPending()
    {
        SoCDevicePairingServiceFixture fixture = new();
        PairingStartResponseDto start = await fixture.StartAsync();

        Result result = await fixture.Service.DenyAsync(start.UserCode, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(SoCDevicePairingStatus.Denied, fixture.Store.FindByUserCode(start.UserCode)!.Status);
    }

    [Fact]
    public async Task DenyAsync_ShouldReturnNotFound_WhenUserCodeIsUnknown()
    {
        SoCDevicePairingServiceFixture fixture = new();

        Result result = await fixture.Service.DenyAsync("UNKNOWN1", CancellationToken.None);

        Assert.True(result.IsNotFound);
    }
}
