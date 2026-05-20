namespace SolarTracker.Application.Interfaces.Realtime;

public interface ISoCConnectionRegistry
{

    string? Register(int deviceId, int installationSiteId, string connectionId, out int? displacedDeviceId);

    bool Unregister(int deviceId, string connectionId);

    string? GetConnectionId(int deviceId);

    string? GetConnectionIdByInstallationSite(int installationSiteId);

    bool TryUnregisterInstallationSite(int installationSiteId, out int deviceId);

    IReadOnlyCollection<int> ConnectedDeviceIds { get; }
}
