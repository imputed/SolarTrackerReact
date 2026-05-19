using System.ComponentModel.DataAnnotations;

using SolarTracker.SoCInterface.Enums;
namespace SolarTracker.SoCInterface.Presentation.Configuration;

public sealed class SoCInterfaceClientOptions
{
    public const string SectionName = "SoCInterface";

    [Required, Url]
    public string BackendUrl { get; set; } = string.Empty;

    public string DeviceToken { get; set; } = string.Empty;

    [Required]
    public string DeviceTokenStorePath { get; set; } = "./data/device-token";

    public SoCInterfaceMode Mode { get; set; } = SoCInterfaceMode.Fake;

    public Guid HardwareConfigurationGuid { get; set; }

    public PanelSensorCapabilitiesOptions Capabilities { get; set; } = new();

    public I2cBusOptions I2c { get; set; } = new();

    public List<GpioPinSetOptions> PinSets { get; set; } = [];
}
