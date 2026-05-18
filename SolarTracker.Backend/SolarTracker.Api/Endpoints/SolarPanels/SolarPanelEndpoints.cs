using SolarTracker.Application.Dtos.PanelInstrumentation;
using SolarTracker.Application.Dtos.SolarPanel;

namespace SolarTracker.Api.Endpoints.SolarPanels;

internal static class SolarPanelEndpoints
{
    internal static IEndpointRouteBuilder MapSolarPanelEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/solar-panels")
            .WithTags("SolarPanels");

        group.MapPost("/analyze", SolarPanelHandlers.AnalyzeAsync)
            .WithName("AnalyzeSolarPanels")
            .Produces<IReadOnlyList<SolarPanelDto>>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/{id:int}", SolarPanelHandlers.GetByIdAsync)
            .WithName("GetSolarPanelById")
            .Produces<SolarPanelDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/{id:int}/move-to-optimum", SolarPanelHandlers.MoveToOptimumAsync)
            .WithName("MoveSolarPanelToOptimum")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/{id:int}/move-up", SolarPanelHandlers.MoveUpAsync)
            .WithName("MoveSolarPanelUp")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/{id:int}/move-down", SolarPanelHandlers.MoveDownAsync)
            .WithName("MoveSolarPanelDown")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/{id:int}/stop", SolarPanelHandlers.StopAsync)
            .WithName("StopSolarPanel")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/{id:int}/live-instrumentation", SolarPanelHandlers.ReadLiveInstrumentationAsync)
            .WithName("ReadSolarPanelLiveInstrumentation")
            .Produces<LivePanelInstrumentationDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", SolarPanelHandlers.CreateAsync)
            .WithName("CreateSolarPanel")
            .Produces<SolarPanelDto>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        group.MapPut("/{id:int}", SolarPanelHandlers.PutAsync)
            .WithName("UpdateSolarPanel")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        group.MapDelete("/{id:int}", SolarPanelHandlers.DeleteAsync)
            .WithName("DeleteSolarPanel")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }
}
