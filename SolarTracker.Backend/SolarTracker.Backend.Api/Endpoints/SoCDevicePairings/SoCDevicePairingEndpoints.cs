using SolarTracker.SoCContracts.Api;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Api.Endpoints.SoCDevicePairings;

internal static class SoCDevicePairingEndpoints
{
    internal static IEndpointRouteBuilder MapSoCDevicePairingEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(SoCApiRouteCatalog.SoCPairingsPath)
            .WithTags("SoCDevicePairings");

        group.MapPost("/start", SoCDevicePairingHandlers.StartAsync)
            .WithName("StartSoCDevicePairing")
            .Produces<PairingStartResponseDto>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        group.MapPost("/token", SoCDevicePairingHandlers.PollAsync)
            .WithName("PollSoCDevicePairingToken")
            .Produces<PairingPollResultDto>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/pending", SoCDevicePairingHandlers.ListPendingAsync)
            .WithName("ListSoCDevicePairingsPending")
            .Produces<IReadOnlyList<PairingPendingDto>>(StatusCodes.Status200OK);

        group.MapPost("/{userCode}/approve", SoCDevicePairingHandlers.ApproveAsync)
            .WithName("ApproveSoCDevicePairing")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPost("/{userCode}/deny", SoCDevicePairingHandlers.DenyAsync)
            .WithName("DenySoCDevicePairing")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return app;
    }
}
