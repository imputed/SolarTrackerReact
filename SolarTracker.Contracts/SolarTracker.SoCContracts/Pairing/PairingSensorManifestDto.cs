namespace SolarTracker.SoCContracts.Pairing;

public sealed record PairingSensorManifestDto(
    string Type,
    int MultiplexerChannel,
    int DeviceAddress);
