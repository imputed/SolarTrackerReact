namespace SolarTracker.Infrastructure.Persistence.Entities;

public sealed class PanelInstrumentationCaptureScheduleConfigurationDb
{
    public int Id { get; set; }

    public int IntervalMinutes { get; set; }
}
