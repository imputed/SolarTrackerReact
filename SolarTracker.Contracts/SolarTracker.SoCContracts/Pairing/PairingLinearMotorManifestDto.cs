namespace SolarTracker.SoCContracts.Pairing;

public sealed record PairingLinearMotorManifestDto(
    int LinearMotorId,
    string Type,
    int MoveUpPin,
    int MoveDownPin);
