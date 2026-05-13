namespace SolarTracker.Application.Dtos.SoCDevicePairing;

public sealed record PairingPollResultDto(
    PairingTokenStatus Status,
    string? Token);
