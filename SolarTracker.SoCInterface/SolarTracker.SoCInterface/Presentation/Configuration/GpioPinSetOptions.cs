using System.ComponentModel.DataAnnotations;

namespace SolarTracker.SoCInterface.Presentation.Configuration;

public sealed class GpioPinSetOptions
{
    [Range(1, int.MaxValue)]
    public int SolarPanelId { get; set; }

    [Required]
    public I2cSensorOptions TiltSensor { get; set; } = new()
    {
        Type = "MPU6050",
        MultiplexerChannel = 0,
        DeviceAddress = 104,
    };

    [Required]
    public I2cSensorOptions CurrentSensor { get; set; } = new()
    {
        Type = "INA219",
        MultiplexerChannel = 1,
        DeviceAddress = 64,
    };

    [MinLength(1)]
    public List<LinearMotorPinOptions> LinearMotors { get; set; } = [];
}
