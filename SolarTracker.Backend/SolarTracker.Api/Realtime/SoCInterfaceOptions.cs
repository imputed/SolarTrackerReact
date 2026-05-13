using System.ComponentModel.DataAnnotations;

namespace SolarTracker.Api.Realtime;

public sealed class SoCInterfaceOptions
{
    public const string SectionName = "SoCInterface";

    [Required]
    public SoCInterfaceMode Mode { get; set; } = SoCInterfaceMode.Fake;
}

public enum SoCInterfaceMode
{

    Fake = 0,

    SignalR = 1,
}
