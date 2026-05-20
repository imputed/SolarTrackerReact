using System.ComponentModel.DataAnnotations;
using SolarTracker.Application.Enums;

namespace SolarTracker.Api.Realtime;

public sealed class SoCInterfaceOptions
{
    public const string SectionName = "SoCInterface";

    [Required]
    public SoCInterfaceMode Mode { get; set; } = SoCInterfaceMode.Fake;
}
