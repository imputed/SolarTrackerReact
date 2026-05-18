namespace SolarTracker.SoCContracts.Realtime.Contracts;

public enum PanelInstrumentationSampleStatus
{
    Complete = 0,
    PartialTiltOnly = 1,
    PartialCurrentOnly = 2,
    Unsupported = 3,
}
