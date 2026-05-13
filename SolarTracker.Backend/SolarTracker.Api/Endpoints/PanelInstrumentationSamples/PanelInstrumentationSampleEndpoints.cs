using SolarTracker.Application.Dtos.PanelInstrumentationSample;

namespace SolarTracker.Api.Endpoints.PanelInstrumentationSamples;

internal static class PanelInstrumentationSampleEndpoints
{
    internal static IEndpointRouteBuilder MapPanelInstrumentationSampleEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/panel-instrumentation-samples")
            .WithTags("PanelInstrumentationSamples");

        group.MapPost("/analyze", PanelInstrumentationSampleHandlers.AnalyzeAsync)
            .WithName("AnalyzePanelInstrumentationSamples")
            .Produces<IReadOnlyList<PanelInstrumentationSampleDto>>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        return app;
    }
}
