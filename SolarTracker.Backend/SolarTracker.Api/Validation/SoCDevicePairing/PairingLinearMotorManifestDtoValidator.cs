using FluentValidation;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Api.Validation.SoCDevicePairing;

public sealed class PairingLinearMotorManifestDtoValidator : AbstractValidator<PairingLinearMotorManifestDto>
{
    public PairingLinearMotorManifestDtoValidator()
    {
        RuleFor(d => d.LinearMotorId).GreaterThan(0);
        RuleFor(d => d.Type).NotEmpty().MaximumLength(128);
        RuleFor(d => d.MoveUpPin).GreaterThanOrEqualTo(0);
        RuleFor(d => d.MoveDownPin).GreaterThanOrEqualTo(0);
        RuleFor(d => d.MoveDownPin).NotEqual(d => d.MoveUpPin);
    }
}
