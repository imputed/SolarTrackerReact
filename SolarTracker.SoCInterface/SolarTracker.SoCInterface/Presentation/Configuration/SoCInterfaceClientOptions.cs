using System.ComponentModel.DataAnnotations;

namespace SolarTracker.SoCInterface.Presentation.Configuration;

/// <summary>
/// Runtime configuration for the SoC client. Bound from the
/// <c>SoCInterface</c> configuration section.
/// </summary>
public sealed class SoCInterfaceClientOptions
{
    public const string SectionName = "SoCInterface";

    /// <summary>Base URL of the backend, e.g. <c>http://solartracker-backend.local:8080</c>.</summary>
    [Required, Url]
    public string BackendUrl { get; set; } = string.Empty;

    /// <summary>
    /// Bearer token issued by <c>POST /api/v1/soc-devices</c>. Loaded from user
    /// secrets or the systemd environment; never committed.
    /// </summary>
    [Required]
    public string DeviceToken { get; set; } = string.Empty;

    /// <summary>Hardware adapter selection.</summary>
    public SoCInterfaceMode Mode { get; set; } = SoCInterfaceMode.Fake;
}
