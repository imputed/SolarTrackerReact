namespace SolarTracker.SoCContracts.Pairing;

public sealed record PairingMatchedSoCDeviceDto(
    int DeviceId,
    int InstallationSiteId,
    string InstallationSiteName,
    string Name);
