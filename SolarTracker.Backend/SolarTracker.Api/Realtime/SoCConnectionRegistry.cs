using System.Collections.Concurrent;
using SolarTracker.Application.Interfaces.Realtime;

namespace SolarTracker.Api.Realtime;

internal sealed class SoCConnectionRegistry : ISoCConnectionRegistry
{
    private readonly ConcurrentDictionary<int, ConnectedDevice> _byDeviceId = new();
    private readonly ConcurrentDictionary<int, int> _siteIdToDeviceId = new();

    public void Register(int deviceId, int installationSiteId, string connectionId)
    {
        ArgumentException.ThrowIfNullOrEmpty(connectionId);

        ConnectedDevice descriptor = new(deviceId, installationSiteId, connectionId);
        _byDeviceId[deviceId] = descriptor;
        _siteIdToDeviceId[installationSiteId] = deviceId;
    }

    public bool Unregister(int deviceId, string connectionId)
    {
        if (!_byDeviceId.TryGetValue(deviceId, out ConnectedDevice descriptor))
            return false;

        if (!string.Equals(descriptor.ConnectionId, connectionId, StringComparison.Ordinal))
            return false;

        if (!_byDeviceId.TryRemove(KeyValuePair.Create(deviceId, descriptor)))
            return false;

        _siteIdToDeviceId.TryRemove(KeyValuePair.Create(descriptor.InstallationSiteId, deviceId));
        return true;
    }

    public string? GetConnectionId(int deviceId) =>
        _byDeviceId.TryGetValue(deviceId, out ConnectedDevice descriptor) ? descriptor.ConnectionId : null;

    public string? GetConnectionIdByInstallationSite(int installationSiteId) =>
        _siteIdToDeviceId.TryGetValue(installationSiteId, out int deviceId)
            ? GetConnectionId(deviceId)
            : null;

    public IReadOnlyCollection<int> ConnectedDeviceIds => _byDeviceId.Keys.ToArray();

    private readonly record struct ConnectedDevice(int DeviceId, int InstallationSiteId, string ConnectionId);
}
