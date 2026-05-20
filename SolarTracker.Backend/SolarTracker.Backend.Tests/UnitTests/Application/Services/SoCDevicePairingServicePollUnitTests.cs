using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class SoCDevicePairingServicePollUnitTests
{
    [Fact]
    public async Task PollAsync_ShouldReturnPending_WhenPairingIsStillPending()
    {
        SoCDevicePairingServiceFixture fixture = new();
        PairingStartResponseDto start = await fixture.StartAsync();

        PairingPollResultDto result = await fixture.Service.PollAsync(start.DeviceCode, CancellationToken.None);

        Assert.Equal(PairingTokenStatus.Pending, result.Status);
        Assert.Null(result.Token);
    }

    [Fact]
    public async Task PollAsync_ShouldReturnExpired_WhenDeviceCodeIsUnknown()
    {
        SoCDevicePairingServiceFixture fixture = new();

        PairingPollResultDto result = await fixture.Service.PollAsync("unknown-device-code", CancellationToken.None);

        Assert.Equal(PairingTokenStatus.Expired, result.Status);
        Assert.Null(result.Token);
    }

    [Fact]
    public async Task PollAsync_ShouldReturnExpiredAndRemovePairing_WhenPairingHasExpired()
    {
        SoCDevicePairingServiceFixture fixture = new();
        PairingStartResponseDto start = await fixture.StartAsync();

        fixture.TimeProvider.Advance(TimeSpan.FromSeconds(start.ExpiresInSeconds + 1));

        PairingPollResultDto result = await fixture.Service.PollAsync(start.DeviceCode, CancellationToken.None);

        Assert.Equal(PairingTokenStatus.Expired, result.Status);
        Assert.Null(fixture.Store.FindByDeviceCode(start.DeviceCode));
    }

    [Fact]
    public async Task PollAsync_ShouldReturnApprovedAndConsumeToken_WhenPairingWasApproved()
    {
        SoCDevicePairingServiceFixture fixture = new();
        PairingStartResponseDto start = await fixture.StartAsync();
        fixture.SetupInstallationSite(7);
        fixture.SetupNoExistingDevice(7);
        fixture.CaptureAddedDeviceId(42);
        await fixture.Service.ApproveAsync(
            start.UserCode,
            new ApproveSoCDevicePairingDto(7, "rpi"),
            CancellationToken.None);

        PairingPollResultDto result = await fixture.Service.PollAsync(start.DeviceCode, CancellationToken.None);

        Assert.Equal(PairingTokenStatus.Approved, result.Status);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Null(fixture.Store.FindByDeviceCode(start.DeviceCode));
    }

    [Fact]
    public async Task PollAsync_ShouldReturnDeniedAndRemovePairing_WhenPairingWasDenied()
    {
        SoCDevicePairingServiceFixture fixture = new();
        PairingStartResponseDto start = await fixture.StartAsync();
        await fixture.Service.DenyAsync(start.UserCode, CancellationToken.None);

        PairingPollResultDto result = await fixture.Service.PollAsync(start.DeviceCode, CancellationToken.None);

        Assert.Equal(PairingTokenStatus.Denied, result.Status);
        Assert.Null(result.Token);
        Assert.Null(fixture.Store.FindByDeviceCode(start.DeviceCode));
    }
}
