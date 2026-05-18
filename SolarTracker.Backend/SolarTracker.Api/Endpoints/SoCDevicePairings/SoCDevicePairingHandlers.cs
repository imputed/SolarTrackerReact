using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using SolarTracker.Api.Errors;
using SolarTracker.Api.Infrastructure;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Results;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Api.Endpoints.SoCDevicePairings;

internal static class SoCDevicePairingHandlers
{
    internal static async Task<Results<Ok<PairingStartResponseDto>, ValidationProblem>> StartAsync(
        PairingStartRequestDto dto,
        IValidator<PairingStartRequestDto> validator,
        ISoCDevicePairingService service,
        CancellationToken cancellationToken)
    {
        FluentValidation.Results.ValidationResult validation = await validator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        PairingStartResponseDto response = await service.StartAsync(dto, cancellationToken);
        return TypedResults.Ok(response);
    }

    internal static async Task<Results<Ok<PairingPollResultDto>, ValidationProblem>> PollAsync(
        PairingTokenRequestDto dto,
        IValidator<PairingTokenRequestDto> validator,
        ISoCDevicePairingService service,
        CancellationToken cancellationToken)
    {
        FluentValidation.Results.ValidationResult validation = await validator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        PairingPollResultDto result = await service.PollAsync(dto.DeviceCode, cancellationToken);
        return TypedResults.Ok(result);
    }

    internal static async Task<Ok<IReadOnlyList<PairingPendingDto>>> ListPendingAsync(
        ISoCDevicePairingService service,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<PairingPendingDto> pending = await service.ListPendingAsync(cancellationToken);
        return TypedResults.Ok(pending);
    }

    internal static async Task<Results<NoContent, ValidationProblem, NotFound, ProblemHttpResult>> ApproveAsync(
        string userCode,
        ApproveSoCDevicePairingDto dto,
        IValidator<ApproveSoCDevicePairingDto> validator,
        ISoCDevicePairingService service,
        CancellationToken cancellationToken)
    {
        FluentValidation.Results.ValidationResult validation = await validator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        Result result = await service.ApproveAsync(userCode, dto, cancellationToken);
        if (result.IsSuccess)
            return TypedResults.NoContent();

        if (result.IsNotFound)
            return TypedResults.NotFound();

        ResultError error = result.Error!.Value;
        var problem = ApiProblemCatalog.SoCDevicePairingConflict(error.Message);
        return TypedResults.Problem(
            title: problem.Title,
            detail: problem.Detail,
            statusCode: StatusCodes.Status409Conflict);
    }

    internal static async Task<Results<NoContent, NotFound, ProblemHttpResult>> DenyAsync(
        string userCode,
        ISoCDevicePairingService service,
        CancellationToken cancellationToken)
    {
        Result result = await service.DenyAsync(userCode, cancellationToken);
        if (result.IsSuccess)
            return TypedResults.NoContent();

        if (result.IsNotFound)
            return TypedResults.NotFound();

        ResultError error = result.Error!.Value;
        var problem = ApiProblemCatalog.SoCDevicePairingConflict(error.Message);
        return TypedResults.Problem(
            title: problem.Title,
            detail: problem.Detail,
            statusCode: StatusCodes.Status409Conflict);
    }
}
