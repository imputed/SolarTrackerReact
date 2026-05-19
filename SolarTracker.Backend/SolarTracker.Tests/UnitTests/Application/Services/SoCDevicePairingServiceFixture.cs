using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Application.Authentication;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Services;
using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Authentication;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Tests.UnitTests.Application.Services;

internal sealed class SoCDevicePairingServiceFixture
{
    public static readonly DateTimeOffset Now = new(2026, 5, 13, 12, 0, 0, TimeSpan.Zero);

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

    public static PairingStartRequestDto BuildManifest() =>
        new(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            [
                new PairingSolarModuleManifestDto(
                    BuildSolarModuleGuid(),
                    new PairingSensorManifestDto("MPU6050"),
                    new PairingSensorManifestDto("INA219"),
                    [new PairingLinearMotorManifestDto("L298N", 1)]),
            ]);

    public static Guid BuildSolarModuleGuid() =>
        Guid.Parse("22222222-2222-2222-2222-222222222222");
}

internal sealed class AdvanceableTimeProvider(DateTimeOffset start) : TimeProvider
{
    private DateTimeOffset now = start;

    public override DateTimeOffset GetUtcNow() => now;

    public void Advance(TimeSpan delta) => now = now.Add(delta);
}
