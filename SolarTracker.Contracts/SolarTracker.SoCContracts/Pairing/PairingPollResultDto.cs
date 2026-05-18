namespace SolarTracker.SoCContracts.Pairing;

public sealed record PairingPollResultDto(
    PairingTokenStatus Status,
    string? Token,
    IReadOnlyList<PairingSolarModuleAssignmentDto> SolarModules);
