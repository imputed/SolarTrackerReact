using FluentValidation;
using SolarTracker.Application.Dtos.SoCDevicePairing;

namespace SolarTracker.Api.Validation.SoCDevicePairing;

public sealed class ApproveSoCDevicePairingDtoValidator : AbstractValidator<ApproveSoCDevicePairingDto>
{
    public ApproveSoCDevicePairingDtoValidator()
    {
        RuleFor(d => d.InstallationSiteId).GreaterThan(0);
        RuleFor(d => d.Name).NotEmpty().MaximumLength(128);
    }
}
