namespace SolarTracker.SoCInterface.Presentation.Configuration;

/// <summary>
/// Selects which set of hardware adapters is registered: real GPIO for the
/// SoC, or in-process fakes for workstation/CI runs.
/// </summary>
public enum SoCInterfaceMode
{
    /// <summary>In-process fakes; no GPIO is touched. Suitable for development and CI.</summary>
    Fake = 0,

    /// <summary>Real <c>System.Device.Gpio</c> adapters; requires running on the SoC.</summary>
    Real = 1,
}
