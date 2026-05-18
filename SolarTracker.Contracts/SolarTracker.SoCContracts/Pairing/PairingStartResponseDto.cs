namespace SolarTracker.SoCContracts.Pairing;

public sealed record PairingStartResponseDto(
    string DeviceCode,
    string UserCode,
    string FormattedUserCode,
    string VerificationUri,
    int IntervalSeconds,
    int ExpiresInSeconds);
