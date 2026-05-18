using SolarTracker.Application.Dtos.LinearMotor;

namespace SolarTracker.Api.Endpoints.LinearMotors;

internal static class LinearMotorEndpoints
{
    internal static IEndpointRouteBuilder MapLinearMotorEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/linear-motors")
            .WithTags("LinearMotors");

        group.MapPost("/analyze", LinearMotorHandlers.AnalyzeAsync)
            .WithName("AnalyzeLinearMotors")
            .Produces<IReadOnlyList<LinearMotorDto>>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/{id:int}", LinearMotorHandlers.GetByIdAsync)
            .WithName("GetLinearMotorById")
            .Produces<LinearMotorDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/{id:int}/move-up", LinearMotorSteeringHandlers.MoveUpAsync)
            .WithName("MoveLinearMotorUp")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/{id:int}/move-down", LinearMotorSteeringHandlers.MoveDownAsync)
            .WithName("MoveLinearMotorDown")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/{id:int}/stop", LinearMotorSteeringHandlers.StopAsync)
            .WithName("StopLinearMotor")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPut("/{id:int}", LinearMotorHandlers.PutAsync)
            .WithName("UpdateLinearMotor")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        return app;
    }
}
