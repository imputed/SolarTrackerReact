namespace SolarTracker.Application.Dtos.SoCDevicePairing;

public sealed record ApproveSoCDevicePairingDto(
    int InstallationSiteId,
    string Name);
