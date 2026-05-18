namespace SolarTracker.Infrastructure.Persistence.Entities;

public sealed class HardwareTypeDb
{
    public int Id { get; set; }

    public required string Key { get; set; }

    public required string DisplayName { get; set; }

    public required string Category { get; set; }

    public required string Description { get; set; }
}
