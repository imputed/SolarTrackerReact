using FluentValidation;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Api.Validation.SoCDevicePairing;

public sealed class PairingStartRequestDtoValidator : AbstractValidator<PairingStartRequestDto>
{
    public PairingStartRequestDtoValidator()
    {
        RuleFor(d => d.HardwareConfigurationGuid).NotEqual(Guid.Empty);
        RuleFor(d => d.SolarModules).NotEmpty();
        RuleForEach(d => d.SolarModules).SetValidator(new PairingSolarModuleManifestDtoValidator());
    }
}
