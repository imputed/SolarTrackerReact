using FluentValidation;
using SolarTracker.Application.Authentication;
using SolarTracker.Application.Dtos.SoCDevicePairing;

namespace SolarTracker.Api.Validation.SoCDevicePairing;

public sealed class PairingTokenRequestDtoValidator : AbstractValidator<PairingTokenRequestDto>
{
    public PairingTokenRequestDtoValidator()
    {
        RuleFor(d => d.DeviceCode)
            .NotEmpty()
            .Length(SoCDeviceToken.PlaintextLength);
    }
}
