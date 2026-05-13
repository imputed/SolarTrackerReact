namespace SolarTracker.Application.Interfaces.Realtime;

/// <summary>
/// Maps authenticated SoC device ids to their currently active SignalR
/// connection. Adapters use this map to address commands at the correct
/// device when one SoC owns exactly one installation site.
/// </summary>
public interface ISoCConnectionRegistry
{
    void Register(int deviceId, int installationSiteId, string connectionId);

    bool Unregister(int deviceId, string connectionId);

    string? GetConnectionId(int deviceId);

    string? GetConnectionIdByInstallationSite(int installationSiteId);

    IReadOnlyCollection<int> ConnectedDeviceIds { get; }
}
