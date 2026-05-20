using FluentValidation;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Api.Validation.SoCDevicePairing;

public sealed class PairingSensorManifestDtoValidator : AbstractValidator<PairingSensorManifestDto>
{
    public PairingSensorManifestDtoValidator()
    {
        RuleFor(d => d.Type).NotEmpty().MaximumLength(128);
    }
}
