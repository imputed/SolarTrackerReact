using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Moq;
using SolarTracker.Application.Authentication;
using SolarTracker.Application.Dtos.SoCDevice;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Results;
using SolarTracker.Application.Services;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class SoCDeviceServiceUnitTests
{
    [Fact]
    public async Task AddAsync_ShouldIssueTokenAndPersistHashedDevice_WhenInstallationSiteExistsAndIsFree()
    {
        // Arrange
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        DateTimeOffset now = new(2026, 5, 13, 9, 30, 0, TimeSpan.Zero);
        FakeTimeProvider timeProvider = new(now);

        Mock<ISoCDeviceRepository> repository = new();
        repository.Setup(x => x.AddAsync(It.IsAny<SoCDevice>(), cancellationToken))
            .Callback<SoCDevice, CancellationToken>((entity, _) => entity.Id = 42)
            .Returns(ValueTask.CompletedTask);

        Mock<ISoCDeviceQueryHandler> queryHandler = new();
        queryHandler.Setup(x => x.ExistsForInstallationSiteAsync(5, cancellationToken))
            .Returns(new ValueTask<bool>(false));

        Mock<IInstallationSiteQueryHandler> installationSiteQueryHandler = new();
        installationSiteQueryHandler
            .Setup(x => x.GetByIdAsync(5, cancellationToken))
            .Returns(new ValueTask<InstallationSite?>(new InstallationSite { Id = 5, Name = "Smoke site" }));

        SoCDeviceService service = new(
            repository.Object,
            queryHandler.Object,
            installationSiteQueryHandler.Object,
            timeProvider,
            NullLogger<SoCDeviceService>.Instance);
        CreateSoCDeviceDto dto = new(5, "rpi-roof");

        // Act
        Result<SoCDeviceIssuanceDto> result = await service.AddAsync(dto, cancellationToken);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value.Id);
        Assert.Equal(5, result.Value.InstallationSiteId);
        Assert.Equal("rpi-roof", result.Value.Name);
        Assert.Equal(now, result.Value.CreatedAt);
        Assert.False(string.IsNullOrEmpty(result.Value.Token));

        string expectedHash = SoCDeviceToken.Hash(result.Value.Token);
        repository.Verify(
            x => x.AddAsync(
                It.Is<SoCDevice>(entity =>
                    entity.InstallationSiteId == 5 &&
                    entity.Name == "rpi-roof" &&
                    entity.TokenHash == expectedHash &&
                    entity.CreatedAt == now &&
                    entity.LastSeenAt == null &&
                    entity.IsActive),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task AddAsync_ShouldReturnNotFound_WhenInstallationSiteDoesNotExist()
    {
        // Arrange
        CancellationToken cancellationToken = new CancellationTokenSource().Token;

        Mock<ISoCDeviceRepository> repository = new();
        Mock<ISoCDeviceQueryHandler> queryHandler = new();
        Mock<IInstallationSiteQueryHandler> installationSiteQueryHandler = new();
        installationSiteQueryHandler
            .Setup(x => x.GetByIdAsync(99, cancellationToken))
            .Returns(new ValueTask<InstallationSite?>((InstallationSite?)null));

        SoCDeviceService service = new(
            repository.Object,
            queryHandler.Object,
            installationSiteQueryHandler.Object,
            new FakeTimeProvider(),
            NullLogger<SoCDeviceService>.Instance);
        CreateSoCDeviceDto dto = new(99, "ghost-pi");

        // Act
        Result<SoCDeviceIssuanceDto> result = await service.AddAsync(dto, cancellationToken);

        // Assert
        Assert.True(result.IsNotFound);
        Assert.Equal("installation-site-missing-for-soc-device", result.Error!.Value.Code);
        repository.Verify(
            x => x.AddAsync(It.IsAny<SoCDevice>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task AddAsync_ShouldReturnFailure_WhenInstallationSiteAlreadyHasDevice()
    {
        // Arrange
        CancellationToken cancellationToken = new CancellationTokenSource().Token;

        Mock<ISoCDeviceRepository> repository = new();
        Mock<ISoCDeviceQueryHandler> queryHandler = new();
        queryHandler.Setup(x => x.ExistsForInstallationSiteAsync(5, cancellationToken))
            .Returns(new ValueTask<bool>(true));

        Mock<IInstallationSiteQueryHandler> installationSiteQueryHandler = new();
        installationSiteQueryHandler
            .Setup(x => x.GetByIdAsync(5, cancellationToken))
            .Returns(new ValueTask<InstallationSite?>(new InstallationSite { Id = 5, Name = "Smoke site" }));

        SoCDeviceService service = new(
            repository.Object,
            queryHandler.Object,
            installationSiteQueryHandler.Object,
            new FakeTimeProvider(),
            NullLogger<SoCDeviceService>.Instance);
        CreateSoCDeviceDto dto = new(5, "rpi-clone");

        // Act
        Result<SoCDeviceIssuanceDto> result = await service.AddAsync(dto, cancellationToken);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.False(result.IsNotFound);
        Assert.Equal("installation-site-already-has-soc-device", result.Error!.Value.Code);
        repository.Verify(
            x => x.AddAsync(It.IsAny<SoCDevice>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDelegateToRepository_WhenInvoked()
    {
        // Arrange
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISoCDeviceRepository> repository = new();
        repository.Setup(x => x.DeleteAsync(7, cancellationToken)).Returns(ValueTask.CompletedTask);

        SoCDeviceService service = new(
            repository.Object,
            new Mock<ISoCDeviceQueryHandler>().Object,
            new Mock<IInstallationSiteQueryHandler>().Object,
            new FakeTimeProvider(),
            NullLogger<SoCDeviceService>.Instance);

        // Act
        await service.DeleteAsync(7, cancellationToken);

        // Assert
        repository.Verify(x => x.DeleteAsync(7, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task TouchLastSeenAsync_ShouldDelegateToRepository_WhenInvoked()
    {
        // Arrange
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        DateTimeOffset timestamp = new(2026, 5, 13, 10, 0, 0, TimeSpan.Zero);
        Mock<ISoCDeviceRepository> repository = new();
        repository.Setup(x => x.TouchLastSeenAsync(11, timestamp, cancellationToken))
            .Returns(ValueTask.CompletedTask);

        SoCDeviceService service = new(
            repository.Object,
            new Mock<ISoCDeviceQueryHandler>().Object,
            new Mock<IInstallationSiteQueryHandler>().Object,
            new FakeTimeProvider(),
            NullLogger<SoCDeviceService>.Instance);

        // Act
        await service.TouchLastSeenAsync(11, timestamp, cancellationToken);

        // Assert
        repository.Verify(x => x.TouchLastSeenAsync(11, timestamp, cancellationToken), Times.Once);
    }
}
