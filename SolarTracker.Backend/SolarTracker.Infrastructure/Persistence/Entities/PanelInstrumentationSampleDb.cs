namespace SolarTracker.Infrastructure.Persistence.Entities;

public sealed class PanelInstrumentationSampleDb
{
    public long Id { get; set; }

    public int SolarPanelId { get; set; }

    public SolarPanelDb SolarPanel { get; set; } = null!;

    public DateTime RecordedAtUtc { get; set; }

    public double TiltDegrees { get; set; }

    public double CurrentMilliamps { get; set; }
}
