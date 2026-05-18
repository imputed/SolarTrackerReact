namespace SolarTracker.SoCContracts.HardwareTypes;

public sealed record SoCHardwareTypeDto(
    string Key,
    string DisplayName,
    string Category,
    string Description);
