using System.ComponentModel.DataAnnotations;

namespace SolarTracker.Api.Realtime;

/// <summary>
/// Strongly typed configuration for the SoC interface integration. Bound from
/// the <c>SoCInterface</c> section of the application configuration.
/// </summary>
public sealed class SoCInterfaceOptions
{
    public const string SectionName = "SoCInterface";

    /// <summary>
    /// Selects which <see cref="SoCInterfaceMode"/> backs the hardware-facing
    /// domain ports (<c>ISteeringCommandReceiver</c> and
    /// <c>ITiltMeasuringUnitPositionReader</c>).
    /// </summary>
    [Required]
    public SoCInterfaceMode Mode { get; set; } = SoCInterfaceMode.Fake;
}

/// <summary>
/// Selects the implementation backing the hardware-facing domain ports.
/// </summary>
public enum SoCInterfaceMode
{
    /// <summary>
    /// In-process fakes that log the intended pin transitions and return
    /// deterministic measurements. Suitable for local development, CI and
    /// Compose-based smoke tests without an attached SoC.
    /// </summary>
    Fake = 0,

    /// <summary>
    /// Adapters that dispatch every steering command and tilt read through
    /// the SoC interface SignalR hub to the device registered for the
    /// targeted installation site.
    /// </summary>
    SignalR = 1,
}
