using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Application.Authentication;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Results;
using SolarTracker.Application.Services;
using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Authentication;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class SoCDevicePairingServiceUnitTests
{
    private static readonly DateTimeOffset Now = new(2026, 5, 13, 12, 0, 0, TimeSpan.Zero);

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
        Assert.Equal(Now, stored.CreatedAt);
        Assert.Equal(Now.AddSeconds(response.ExpiresInSeconds), stored.ExpiresAt);
    }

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
    public async Task DenyAsync_ShouldMarkPairingDenied_WhenPending()
    {
        SoCDevicePairingServiceFixture fixture = new();
        PairingStartResponseDto start = await fixture.StartAsync();

        Result result = await fixture.Service.DenyAsync(start.UserCode, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(SoCDevicePairingStatus.Denied, fixture.Store.FindByUserCode(start.UserCode)!.Status);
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

    [Fact]
    public async Task DenyAsync_ShouldReturnNotFound_WhenUserCodeIsUnknown()
    {
        SoCDevicePairingServiceFixture fixture = new();

        Result result = await fixture.Service.DenyAsync("UNKNOWN1", CancellationToken.None);

        Assert.True(result.IsNotFound);
    }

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

    private sealed class SoCDevicePairingServiceFixture
    {
        public AdvanceableTimeProvider TimeProvider { get; } = new(Now);

        public InMemorySoCDevicePairingStore Store { get; } = new();

        public Mock<ISoCDeviceRepository> DeviceRepository { get; } = new();

        public Mock<IHardwarePairingRepository> HardwarePairingRepository { get; } = new();

        public Mock<ISoCDeviceQueryHandler> DeviceQueryHandler { get; } = new();

        public Mock<IInstallationSiteQueryHandler> InstallationSiteQueryHandler { get; } = new();

        public Mock<ISoCConnectionRegistry> ConnectionRegistry { get; } = new();

        public SoCDevicePairingService Service { get; }

        public SoCDevicePairingServiceFixture()
        {
            Service = new SoCDevicePairingService(
                Store,
                DeviceRepository.Object,
                HardwarePairingRepository.Object,
                DeviceQueryHandler.Object,
                InstallationSiteQueryHandler.Object,
                ConnectionRegistry.Object,
                TimeProvider,
                NullLogger<SoCDevicePairingService>.Instance);
        }

        public ValueTask<PairingStartResponseDto> StartAsync() =>
            Service.StartAsync(BuildManifest(), CancellationToken.None);

        public void SetupInstallationSite(int id)
        {
            InstallationSiteQueryHandler
                .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new InstallationSite { Id = id, Name = "Site", Latitude = 0m, Longitude = 0m });
        }

        public void SetupMissingInstallationSite(int id)
        {
            InstallationSiteQueryHandler
                .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync((InstallationSite?)null);
        }

        public void SetupExistingDevice(int installationSiteId, int existingDeviceId, bool isConnected)
        {
            SoCDevice existing = new()
            {
                Id = existingDeviceId,
                InstallationSiteId = installationSiteId,
                Name = "previous",
                TokenHash = new string('a', 64),
                CreatedAt = Now.AddDays(-1),
                LastSeenAt = isConnected ? Now : null,
                IsActive = true,
            };

            DeviceQueryHandler
                .Setup(x => x.FindByInstallationSiteIdAsync(installationSiteId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existing);

            ConnectionRegistry
                .Setup(x => x.GetConnectionId(existingDeviceId))
                .Returns(isConnected ? "connection-id" : null);
        }

        public void SetupNoExistingDevice(int installationSiteId)
        {
            DeviceQueryHandler
                .Setup(x => x.FindByInstallationSiteIdAsync(installationSiteId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((SoCDevice?)null);
        }

        public void SetupHardwareMatch(int installationSiteId)
        {
            HardwarePairingRepository
                .Setup(x => x.FindExistingInstallationSiteIdAsync(
                    It.IsAny<PairingStartRequestDto>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(installationSiteId);
        }

        public void SetupTokenReissue()
        {
            DeviceRepository
                .Setup(x => x.ReissueTokenAsync(
                    It.IsAny<int>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);
            HardwarePairingRepository
                .Setup(x => x.ApplyAsync(It.IsAny<int>(), It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([new PairingSolarModuleAssignmentDto(10, BuildSolarModuleGuid())]);
        }

        public void CaptureAddedDeviceId(int assignedId)
        {
            DeviceRepository
                .Setup(x => x.AddAsync(It.IsAny<SoCDevice>(), It.IsAny<CancellationToken>()))
                .Callback<SoCDevice, CancellationToken>((device, _) => device.Id = assignedId)
                .Returns(ValueTask.CompletedTask);
            HardwarePairingRepository
                .Setup(x => x.ApplyAsync(It.IsAny<int>(), It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([new PairingSolarModuleAssignmentDto(10, BuildSolarModuleGuid())]);
        }

        private static PairingStartRequestDto BuildManifest() =>
            new(
                Guid.Parse("11111111-1111-1111-1111-111111111111"),
                [
                    new PairingSolarModuleManifestDto(
                        BuildSolarModuleGuid(),
                        new PairingSensorManifestDto("MPU6050"),
                        new PairingSensorManifestDto("INA219"),
                        [new PairingLinearMotorManifestDto("L298N", 1)]),
                ]);

        private static Guid BuildSolarModuleGuid() =>
            Guid.Parse("22222222-2222-2222-2222-222222222222");
    }

    private sealed class AdvanceableTimeProvider(DateTimeOffset start) : TimeProvider
    {
        private DateTimeOffset now = start;

        public override DateTimeOffset GetUtcNow() => now;

        public void Advance(TimeSpan delta) => now = now.Add(delta);
    }
}
