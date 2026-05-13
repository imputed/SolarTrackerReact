using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Services;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class SoCDeviceServiceUnitTests
{
    [Fact]
    public async Task DeleteAsync_ShouldDelegateToRepository_WhenInvoked()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISoCDeviceRepository> repository = new();
        repository.Setup(x => x.DeleteAsync(7, cancellationToken)).Returns(ValueTask.CompletedTask);

        SoCDeviceService service = new(repository.Object, NullLogger<SoCDeviceService>.Instance);

        await service.DeleteAsync(7, cancellationToken);

        repository.Verify(x => x.DeleteAsync(7, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task TouchLastSeenAsync_ShouldDelegateToRepository_WhenInvoked()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        DateTimeOffset timestamp = new(2026, 5, 13, 10, 0, 0, TimeSpan.Zero);
        Mock<ISoCDeviceRepository> repository = new();
        repository.Setup(x => x.TouchLastSeenAsync(11, timestamp, cancellationToken))
            .Returns(ValueTask.CompletedTask);

        SoCDeviceService service = new(repository.Object, NullLogger<SoCDeviceService>.Instance);

        await service.TouchLastSeenAsync(11, timestamp, cancellationToken);

        repository.Verify(x => x.TouchLastSeenAsync(11, timestamp, cancellationToken), Times.Once);
    }

    [Fact]
    public void SoCDevice_ShouldRoundTripIdentityFields_WhenInitialized()
    {
        SoCDevice device = new()
        {
            Id = 7,
            InstallationSiteId = 3,
            Name = "rpi",
            TokenHash = new string('a', 64),
            CreatedAt = new DateTimeOffset(2026, 5, 13, 8, 0, 0, TimeSpan.Zero),
            LastSeenAt = null,
            IsActive = true,
        };

        Assert.Equal(7, device.Id);
        Assert.True(device.IsActive);
    }
}
