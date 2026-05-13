namespace SolarTracker.Domain.Entities;

public sealed class PanelInstrumentationSample
{
    public long Id { get; set; }

    public int SolarPanelId { get; set; }

    public DateTime RecordedAtUtc { get; set; }

    public double TiltDegrees { get; set; }

    public double CurrentMilliamps { get; set; }
}
