using System.ComponentModel.DataAnnotations;

namespace SolarTracker.SoCInterface.Presentation.Configuration;

public sealed class LinearMotorPinOptions
{
    [Required]
    public string Type { get; set; } = "L298N";

    [Range(1, int.MaxValue)]
    public int LinearMotorId { get; set; }

    [Range(0, int.MaxValue)]
    public int MoveUpPin { get; set; }

    [Range(0, int.MaxValue)]
    public int MoveDownPin { get; set; }
}
