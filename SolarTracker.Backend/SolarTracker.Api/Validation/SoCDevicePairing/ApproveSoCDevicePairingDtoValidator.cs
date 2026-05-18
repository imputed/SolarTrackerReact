using FluentValidation;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Api.Validation.SoCDevicePairing;

public sealed class ApproveSoCDevicePairingDtoValidator : AbstractValidator<ApproveSoCDevicePairingDto>
{
    public ApproveSoCDevicePairingDtoValidator()
    {
        RuleFor(d => d.InstallationSiteId).GreaterThan(0);
        RuleFor(d => d.Name).NotEmpty().MaximumLength(128);
    }
}
