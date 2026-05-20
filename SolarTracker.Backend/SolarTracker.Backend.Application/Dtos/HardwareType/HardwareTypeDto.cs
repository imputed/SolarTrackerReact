namespace SolarTracker.Application.Dtos.HardwareType;

public sealed record HardwareTypeDto(
    int Id,
    string DisplayName,
    string Category,
    string Description);
