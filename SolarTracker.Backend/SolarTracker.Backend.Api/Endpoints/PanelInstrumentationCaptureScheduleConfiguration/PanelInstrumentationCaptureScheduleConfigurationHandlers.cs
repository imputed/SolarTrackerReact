using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using SolarTracker.Application.Dtos.PanelInstrumentationCaptureScheduleConfiguration;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Api.Infrastructure;

namespace SolarTracker.Api.Endpoints.PanelInstrumentationCaptureScheduleConfiguration;

internal static class PanelInstrumentationCaptureScheduleConfigurationHandlers
{
    internal static async Task<Ok<PanelInstrumentationCaptureScheduleConfigurationDto>> GetAsync(
        IPanelInstrumentationCaptureScheduleConfigurationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetAsync(cancellationToken));

    internal static async Task<Results<Ok<PanelInstrumentationCaptureScheduleConfigurationDto>, ValidationProblem>> PutAsync(
        UpdatePanelInstrumentationCaptureScheduleConfigurationDto dto,
        IValidator<UpdatePanelInstrumentationCaptureScheduleConfigurationDto> validator,
        IPanelInstrumentationCaptureScheduleConfigurationService service,
        CancellationToken cancellationToken)
    {
        FluentValidation.Results.ValidationResult validation = await validator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        return TypedResults.Ok(await service.UpdateAsync(dto, cancellationToken));
    }
}
