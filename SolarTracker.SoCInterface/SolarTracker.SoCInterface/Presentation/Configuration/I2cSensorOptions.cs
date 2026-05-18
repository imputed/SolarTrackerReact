using System.ComponentModel.DataAnnotations;

namespace SolarTracker.SoCInterface.Presentation.Configuration;

public sealed class I2cSensorOptions
{
    [Required]
    public string Type { get; set; } = string.Empty;

    [Range(0, 7)]
    public int MultiplexerChannel { get; set; }

    [Range(0, 127)]
    public int DeviceAddress { get; set; }
}
