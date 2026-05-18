using System.ComponentModel.DataAnnotations;

namespace SolarTracker.SoCInterface.Presentation.Configuration;

public sealed class I2cBusOptions
{
    [Range(0, int.MaxValue)]
    public int BusId { get; set; } = 1;

    [Required]
    public I2cMultiplexerOptions Multiplexer { get; set; } = new();
}
