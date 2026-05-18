namespace SolarTracker.SoCContracts.Pairing;

public sealed record PairingStartRequestDto(
    Guid HardwareConfigurationGuid,
    IReadOnlyList<PairingSolarModuleManifestDto> SolarModules);
