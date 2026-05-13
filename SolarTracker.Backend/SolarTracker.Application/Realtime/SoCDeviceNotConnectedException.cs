using System.Globalization;

namespace SolarTracker.Application.Realtime;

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
