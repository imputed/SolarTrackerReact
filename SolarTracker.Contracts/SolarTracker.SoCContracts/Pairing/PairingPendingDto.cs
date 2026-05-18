namespace SolarTracker.SoCContracts.Pairing;

public sealed record PairingPendingDto(
    string UserCode,
    string FormattedUserCode,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt,
    Guid HardwareConfigurationGuid,
    int SolarModuleCount,
    PairingMatchedSoCDeviceDto? MatchedDevice);
