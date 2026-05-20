using FluentValidation;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Api.Validation.SoCDevicePairing;

public sealed class PairingLinearMotorManifestDtoValidator : AbstractValidator<PairingLinearMotorManifestDto>
{
    public PairingLinearMotorManifestDtoValidator()
    {
        RuleFor(d => d.Type).NotEmpty().MaximumLength(128);
        RuleFor(d => d.Ordinal).GreaterThan(0);
    }
}
