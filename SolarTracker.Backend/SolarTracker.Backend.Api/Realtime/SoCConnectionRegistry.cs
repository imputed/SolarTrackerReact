using System.Collections.Concurrent;
using SolarTracker.Application.Interfaces.Realtime;

namespace SolarTracker.Api.Realtime;

internal sealed class SoCConnectionRegistry : ISoCConnectionRegistry
{
    private readonly ConcurrentDictionary<int, ConnectedDevice> _byDeviceId = new();
    private readonly ConcurrentDictionary<int, int> _siteIdToDeviceId = new();

    public string? Register(int deviceId, int installationSiteId, string connectionId, out int? displacedDeviceId)
    {
        ArgumentException.ThrowIfNullOrEmpty(connectionId);

        ConnectedDevice descriptor = new(deviceId, installationSiteId, connectionId);

        string? capturedDisplacedConnectionId = null;
        _byDeviceId.AddOrUpdate(
            deviceId,
            descriptor,
            (_, existing) =>
            {
                capturedDisplacedConnectionId = existing.ConnectionId;
                return descriptor;
            });

        int? capturedDisplacedDeviceId = null;
        _siteIdToDeviceId.AddOrUpdate(
            installationSiteId,
            deviceId,
            (_, existingDeviceId) =>
            {
                if (existingDeviceId != deviceId)
                    capturedDisplacedDeviceId = existingDeviceId;
                return deviceId;
            });

        displacedDeviceId = capturedDisplacedDeviceId;
        return capturedDisplacedConnectionId;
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

    public bool TryUnregisterInstallationSite(int installationSiteId, out int deviceId)
    {
        deviceId = 0;
        if (!_siteIdToDeviceId.TryRemove(installationSiteId, out deviceId))
            return false;

        if (_byDeviceId.TryGetValue(deviceId, out ConnectedDevice descriptor))
            _byDeviceId.TryRemove(KeyValuePair.Create(deviceId, descriptor));

        return true;
    }

    public IReadOnlyCollection<int> ConnectedDeviceIds => _byDeviceId.Keys.ToArray();

    private readonly record struct ConnectedDevice(int DeviceId, int InstallationSiteId, string ConnectionId);
}
