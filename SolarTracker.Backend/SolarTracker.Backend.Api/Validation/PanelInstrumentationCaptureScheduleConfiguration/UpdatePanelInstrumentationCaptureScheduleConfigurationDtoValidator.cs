using FluentValidation;
using SolarTracker.Application.Dtos.PanelInstrumentationCaptureScheduleConfiguration;

namespace SolarTracker.Api.Validation.PanelInstrumentationCaptureScheduleConfiguration;

public sealed class UpdatePanelInstrumentationCaptureScheduleConfigurationDtoValidator
    : AbstractValidator<UpdatePanelInstrumentationCaptureScheduleConfigurationDto>
{
    public UpdatePanelInstrumentationCaptureScheduleConfigurationDtoValidator()
    {
        RuleFor(d => d.IntervalMinutes).InclusiveBetween(1, 1_440);
    }
}
