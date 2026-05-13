namespace SolarTracker.Domain.Entities;

public sealed class PanelInstrumentationCaptureScheduleConfiguration
{
    public const int SingletonId = 1;
    public const int DefaultIntervalMinutes = 5;

    public int Id { get; set; } = SingletonId;

    public int IntervalMinutes { get; set; } = DefaultIntervalMinutes;

    public static PanelInstrumentationCaptureScheduleConfiguration CreateDefault() => new();
}
