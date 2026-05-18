namespace SolarTracker.SoCContracts.Pairing;

public sealed record PairingSolarModuleManifestDto(
    Guid SolarModuleGuid,
    PairingSensorManifestDto TiltSensor,
    PairingSensorManifestDto CurrentSensor,
    IReadOnlyList<PairingLinearMotorManifestDto> LinearMotors);
