using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using SolarTracker.Application.Analysis.InstrumentationSamples;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Mapping;
using SolarTracker.Api.Infrastructure;
using SolarTracker.Application.Dtos.PanelInstrumentationSample;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Api.Endpoints.PanelInstrumentationSamples;

internal static class PanelInstrumentationSampleHandlers
{
    internal static async Task<Results<Ok<IReadOnlyList<PanelInstrumentationSampleDto>>, ValidationProblem>> AnalyzeAsync(
        InstrumentationSampleAnalyzeRequest body,
        IValidator<InstrumentationSampleAnalyzeRequest> validator,
        IPanelInstrumentationSampleQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        FluentValidation.Results.ValidationResult validation = await validator.ValidateAsync(body, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        IReadOnlyList<PanelInstrumentationSample> entities = await queryHandler.AnalyzeAsync(body, cancellationToken);
        IReadOnlyList<PanelInstrumentationSampleDto> dtos = entities.Select(static entity => entity.ToDto()).ToList();
        return TypedResults.Ok(dtos);
    }
}
