using FluentValidation;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Api.Validation.SoCDevicePairing;

public sealed class PairingSolarModuleManifestDtoValidator : AbstractValidator<PairingSolarModuleManifestDto>
{
    public PairingSolarModuleManifestDtoValidator()
    {
        RuleFor(d => d.SolarModuleGuid).NotEqual(Guid.Empty);
        RuleFor(d => d.TiltSensor).NotNull().SetValidator(new PairingSensorManifestDtoValidator());
        RuleFor(d => d.CurrentSensor).NotNull().SetValidator(new PairingSensorManifestDtoValidator());
        RuleFor(d => d.LinearMotors).NotEmpty();
        RuleForEach(d => d.LinearMotors).SetValidator(new PairingLinearMotorManifestDtoValidator());
    }
}
