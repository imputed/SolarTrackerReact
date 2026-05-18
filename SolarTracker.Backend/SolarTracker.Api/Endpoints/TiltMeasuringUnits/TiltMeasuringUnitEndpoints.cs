using SolarTracker.Application.Dtos.TiltMeasuringUnit;

namespace SolarTracker.Api.Endpoints.TiltMeasuringUnits;

internal static class TiltMeasuringUnitEndpoints
{
    internal static IEndpointRouteBuilder MapTiltMeasuringUnitEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/tilt-measuring-units")
            .WithTags("TiltMeasuringUnits");

        group.MapPost("/analyze", TiltMeasuringUnitHandlers.AnalyzeAsync)
            .WithName("AnalyzeTiltMeasuringUnits")
            .Produces<IReadOnlyList<TiltMeasuringUnitDto>>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/{id:int}", TiltMeasuringUnitHandlers.GetByIdAsync)
            .WithName("GetTiltMeasuringUnitById")
            .Produces<TiltMeasuringUnitDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPut("/{id:int}", TiltMeasuringUnitHandlers.PutAsync)
            .WithName("UpdateTiltMeasuringUnit")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        return app;
    }
}
