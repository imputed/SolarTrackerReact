using FluentValidation;
using SolarTracker.Application.Dtos.LinearMotor;

namespace SolarTracker.Api.Validation.LinearMotors;

public sealed class UpdateLinearMotorDtoValidator : AbstractValidator<UpdateLinearMotorDto>
{
    public UpdateLinearMotorDtoValidator()
    {
        RuleFor(d => d.Id).GreaterThan(0);
        RuleFor(d => d.SolarPanelId).GreaterThan(0);
        RuleFor(d => d.Name).MaximumLength(128);
        RuleFor(d => d.Ordinal).GreaterThan(0);
    }
}
