using SolarTracker.Api.Realtime;

namespace SolarTracker.Tests.UnitTests.Api.Realtime;

public sealed class SoCConnectionRegistryUnitTests
{
    [Fact]
    public void Register_ShouldStoreConnectionIdForDeviceAndSite_WhenInvoked()
    {
        SoCConnectionRegistry registry = new();

        string? displaced = registry.Register(11, 5, "conn-1", out int? displacedDeviceId);

        Assert.Null(displaced);
        Assert.Null(displacedDeviceId);
        Assert.Equal("conn-1", registry.GetConnectionId(11));
        Assert.Equal("conn-1", registry.GetConnectionIdByInstallationSite(5));
        Assert.Contains(11, registry.ConnectedDeviceIds);
    }

    [Fact]
    public void Register_ShouldReplaceConnectionIdAndReturnDisplaced_WhenSameDeviceReconnects()
    {
        SoCConnectionRegistry registry = new();
        registry.Register(11, 5, "conn-old", out _);

        string? displaced = registry.Register(11, 5, "conn-new", out int? displacedDeviceId);

        Assert.Equal("conn-old", displaced);
        Assert.Null(displacedDeviceId);
        Assert.Equal("conn-new", registry.GetConnectionId(11));
    }

    [Fact]
    public void Register_ShouldReportDisplacedDeviceId_WhenSiteIsReassignedToDifferentDevice()
    {
        SoCConnectionRegistry registry = new();
        registry.Register(11, 5, "conn-1", out _);

        string? displaced = registry.Register(22, 5, "conn-2", out int? displacedDeviceId);

        Assert.Null(displaced);
        Assert.Equal(11, displacedDeviceId);
        Assert.Equal("conn-2", registry.GetConnectionIdByInstallationSite(5));
        Assert.Equal("conn-2", registry.GetConnectionId(22));
    }

    [Fact]
    public void Unregister_ShouldRemoveMappings_WhenConnectionIdMatches()
    {
        SoCConnectionRegistry registry = new();
        registry.Register(11, 5, "conn-1", out _);

        bool removed = registry.Unregister(11, "conn-1");

        Assert.True(removed);
        Assert.Null(registry.GetConnectionId(11));
        Assert.Null(registry.GetConnectionIdByInstallationSite(5));
        Assert.DoesNotContain(11, registry.ConnectedDeviceIds);
    }

    [Fact]
    public void Unregister_ShouldDoNothing_WhenConnectionIdDoesNotMatch()
    {
        SoCConnectionRegistry registry = new();
        registry.Register(11, 5, "conn-current", out _);

        bool removed = registry.Unregister(11, "conn-stale");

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

    [Fact]
    public void TryUnregisterInstallationSite_ShouldRemoveDeviceAndSiteMappings_WhenSiteIsRegistered()
    {
        SoCConnectionRegistry registry = new();
        registry.Register(11, 5, "conn-1", out _);

        bool removed = registry.TryUnregisterInstallationSite(5, out int deviceId);

        Assert.True(removed);
        Assert.Equal(11, deviceId);
        Assert.Null(registry.GetConnectionId(11));
        Assert.Null(registry.GetConnectionIdByInstallationSite(5));
    }
}
