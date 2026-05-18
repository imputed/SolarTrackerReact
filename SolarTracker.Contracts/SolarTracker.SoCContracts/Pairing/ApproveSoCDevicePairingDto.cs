namespace SolarTracker.SoCContracts.Pairing;

public sealed record ApproveSoCDevicePairingDto(
    int InstallationSiteId,
    string Name);
