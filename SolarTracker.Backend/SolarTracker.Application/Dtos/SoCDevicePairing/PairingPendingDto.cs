namespace SolarTracker.Application.Dtos.SoCDevicePairing;

public sealed record PairingPendingDto(
    string UserCode,
    string FormattedUserCode,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt);
