using FluentValidation;
using SolarTracker.Application.Dtos.SoCDevice;

namespace SolarTracker.Api.Validation.SoCDevices;

public sealed class CreateSoCDeviceDtoValidator : AbstractValidator<CreateSoCDeviceDto>
{
    public CreateSoCDeviceDtoValidator()
    {
        RuleFor(d => d.InstallationSiteId).GreaterThan(0);
        RuleFor(d => d.Name).NotEmpty().MaximumLength(128);
    }
}
