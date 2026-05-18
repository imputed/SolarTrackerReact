using System.ComponentModel.DataAnnotations;

namespace SolarTracker.SoCInterface.Presentation.Configuration;

public sealed class I2cMultiplexerOptions
{
    [Required]
    public string Type { get; set; } = "TCA9548A";

    [Range(0, 127)]
    public int Address { get; set; } = 112;
}
