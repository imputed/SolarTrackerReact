namespace SolarTracker.SoCContracts.Pairing;

public sealed record PairingPendingDto(
    string UserCode,
    string FormattedUserCode,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt);
