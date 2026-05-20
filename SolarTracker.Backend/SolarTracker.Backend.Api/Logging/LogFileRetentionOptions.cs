using System.ComponentModel.DataAnnotations;

namespace SolarTracker.Api.Logging;

public sealed class LogFileRetentionOptions
{
    public const string SectionName = "Logging:FileRetention";

    public const int DefaultRetentionDays = 7;

    public const string DefaultDirectory = "/var/log/solartracker";

    [Required]
    [MinLength(1)]
    public string Directory { get; set; } = DefaultDirectory;

    [Range(1, int.MaxValue)]
    public int RetentionDays { get; set; } = DefaultRetentionDays;
}
