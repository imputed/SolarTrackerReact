using SolarTracker.Api.Realtime;

namespace SolarTracker.Tests.UnitTests.Api.Realtime;

public sealed class SoCConnectionRegistryUnitTests
{
    [Fact]
    public void Register_ShouldStoreConnectionIdForDeviceAndSite_WhenInvoked()
    {
        // Arrange
        SoCConnectionRegistry registry = new();

        // Act
        registry.Register(deviceId: 11, installationSiteId: 5, connectionId: "conn-1");

        // Assert
        Assert.Equal("conn-1", registry.GetConnectionId(11));
        Assert.Equal("conn-1", registry.GetConnectionIdByInstallationSite(5));
        Assert.Contains(11, registry.ConnectedDeviceIds);
    }

    [Fact]
    public void Register_ShouldReplaceConnectionId_WhenSameDeviceReconnects()
    {
        // Arrange
        SoCConnectionRegistry registry = new();
        registry.Register(11, 5, "conn-old");

        // Act
        registry.Register(11, 5, "conn-new");

        // Assert
        Assert.Equal("conn-new", registry.GetConnectionId(11));
    }

    [Fact]
    public void Unregister_ShouldRemoveMappings_WhenConnectionIdMatches()
    {
        // Arrange
        SoCConnectionRegistry registry = new();
        registry.Register(11, 5, "conn-1");

        // Act
        bool removed = registry.Unregister(11, "conn-1");

        // Assert
        Assert.True(removed);
        Assert.Null(registry.GetConnectionId(11));
        Assert.Null(registry.GetConnectionIdByInstallationSite(5));
        Assert.DoesNotContain(11, registry.ConnectedDeviceIds);
    }

    [Fact]
    public void Unregister_ShouldDoNothing_WhenConnectionIdDoesNotMatch()
    {
        // Arrange
        SoCConnectionRegistry registry = new();
        registry.Register(11, 5, "conn-current");

        // Act
        bool removed = registry.Unregister(11, "conn-stale");

        // Assert
        Assert.False(removed);
        Assert.Equal("conn-current", registry.GetConnectionId(11));
    }

    [Fact]
    public void Unregister_ShouldReturnFalse_WhenDeviceIsNotRegistered()
    {
        SoCConnectionRegistry registry = new();

        bool removed = registry.Unregister(99, "missing");

        Assert.False(removed);
    }

    [Fact]
    public void GetConnectionIdByInstallationSite_ShouldReturnNull_WhenSiteIsNotMapped()
    {
        SoCConnectionRegistry registry = new();

        Assert.Null(registry.GetConnectionIdByInstallationSite(123));
    }
}
