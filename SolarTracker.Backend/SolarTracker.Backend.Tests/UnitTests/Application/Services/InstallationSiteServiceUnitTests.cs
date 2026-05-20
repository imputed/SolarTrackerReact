using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Application.Dtos.InstallationSite;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Services;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class InstallationSiteServiceUnitTests
{
    [Fact]
    public async Task AddAsync_ShouldPersistMappedEntityAndReturnId_WhenDtoIsValid()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<IInstallationSiteRepository> repository = new();
        repository.Setup(x => x.AddAsync(It.IsAny<InstallationSite>(), cancellationToken))
            .Callback<InstallationSite, CancellationToken>((entity, _) => entity.Id = 42)
            .Returns(ValueTask.CompletedTask);

        InstallationSiteService service = CreateService(repository);
        CreateInstallationSiteDto dto = new("Primary site", 50.1m, 8.6m);

        int id = await service.AddAsync(dto, cancellationToken);

        Assert.Equal(42, id);
        repository.Verify(
            x => x.AddAsync(
                It.Is<InstallationSite>(entity =>
                    entity.Name == "Primary site" &&
                    entity.Latitude == 50.1m &&
                    entity.Longitude == 8.6m &&
                    entity.SolarPanels.Count == 0),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistMappedEntity_WhenDtoIsValid()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<IInstallationSiteRepository> repository = new();
        repository.Setup(x => x.UpdateAsync(It.IsAny<InstallationSite>(), cancellationToken))
            .Returns(ValueTask.CompletedTask);

        InstallationSiteService service = CreateService(repository);
        UpdateInstallationSiteDto dto = new(7, "Updated site", 49.2m, 9.4m);

        await service.UpdateAsync(dto, cancellationToken);

        repository.Verify(
            x => x.UpdateAsync(
                It.Is<InstallationSite>(entity =>
                    entity.Id == 7 &&
                    entity.Name == "Updated site" &&
                    entity.Latitude == 49.2m &&
                    entity.Longitude == 9.4m &&
                    entity.SolarPanels.Count == 0),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldForwardIdAndCancellationToken_WhenCalled()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<IInstallationSiteRepository> repository = new();
        repository.Setup(x => x.DeleteAsync(9, cancellationToken)).Returns(ValueTask.CompletedTask);

        InstallationSiteService service = CreateService(repository);

        await service.DeleteAsync(9, cancellationToken);

        repository.Verify(x => x.DeleteAsync(9, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task RevokeConfiguredPairingAsync_ShouldClearHardwareUnregisterConnectionAndDeleteDevice_WhenSiteHasPairing()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<IInstallationSiteRepository> repository = new();
        Mock<IHardwarePairingRepository> hardwarePairingRepository = new();
        Mock<ISoCDeviceQueryHandler> socDeviceQueryHandler = new();
        Mock<ISoCDeviceRepository> socDeviceRepository = new();
        Mock<ISoCInstallationSiteConnectionDisconnect> connectionDisconnect = new();

        hardwarePairingRepository
            .Setup(x => x.ClearConfiguredHardwareAsync(7, cancellationToken))
            .Returns(ValueTask.CompletedTask);
        int disconnectedDeviceId = 13;
        connectionDisconnect
            .Setup(x => x.TryDisconnectAsync(7, cancellationToken))
            .ReturnsAsync(disconnectedDeviceId);
        socDeviceQueryHandler
            .Setup(x => x.FindByInstallationSiteIdAsync(7, cancellationToken))
            .ReturnsAsync(
                new SoCDevice
                {
                    Id = 13,
                    InstallationSiteId = 7,
                    Name = "rpi",
                    TokenHash = "hash",
                    IsActive = true,
                });
        socDeviceRepository
            .Setup(x => x.DeleteAsync(13, cancellationToken))
            .Returns(ValueTask.CompletedTask);

        InstallationSiteService service = CreateService(
            repository,
            hardwarePairingRepository,
            socDeviceQueryHandler,
            socDeviceRepository,
            connectionDisconnect);

        await service.RevokeConfiguredPairingAsync(7, cancellationToken);

        hardwarePairingRepository.Verify(x => x.ClearConfiguredHardwareAsync(7, cancellationToken), Times.Once);
        connectionDisconnect.Verify(x => x.TryDisconnectAsync(7, cancellationToken), Times.Once);
        socDeviceRepository.Verify(x => x.DeleteAsync(13, cancellationToken), Times.Once);
    }

    private static InstallationSiteService CreateService(
        Mock<IInstallationSiteRepository> repository,
        Mock<IHardwarePairingRepository>? hardwarePairingRepository = null,
        Mock<ISoCDeviceQueryHandler>? socDeviceQueryHandler = null,
        Mock<ISoCDeviceRepository>? socDeviceRepository = null,
        Mock<ISoCInstallationSiteConnectionDisconnect>? connectionDisconnect = null) =>
        new(
            repository.Object,
            (hardwarePairingRepository ?? new Mock<IHardwarePairingRepository>()).Object,
            (socDeviceQueryHandler ?? new Mock<ISoCDeviceQueryHandler>()).Object,
            (socDeviceRepository ?? new Mock<ISoCDeviceRepository>()).Object,
            (connectionDisconnect ?? new Mock<ISoCInstallationSiteConnectionDisconnect>()).Object,
            NullLogger<InstallationSiteService>.Instance);
}
