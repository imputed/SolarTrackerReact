using System.Globalization;

namespace SolarTracker.Application.Realtime;

/// <summary>
/// Thrown by SignalR-backed hardware adapters when the installation site
/// has no live SoC connection to dispatch the requested operation to.
/// The domain treats it as a transient movement failure and surfaces the
/// message through <c>SolarPanelMoveResult.MovementFailed</c>.
/// </summary>
public sealed class SoCDeviceNotConnectedException : InvalidOperationException
{
    private const string MessageTemplate =
        "No SoC device is currently connected for installation site {0}.";

    public SoCDeviceNotConnectedException(int installationSiteId)
        : base(string.Format(CultureInfo.InvariantCulture, MessageTemplate, installationSiteId))
    {
        InstallationSiteId = installationSiteId;
    }

    public int InstallationSiteId { get; }
}
