using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using SolarTracker.Api.Errors;
using SolarTracker.Api.Infrastructure;
using SolarTracker.Api.Routing;
using SolarTracker.Application.Dtos.SoCDevice;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Mapping;
using SolarTracker.Application.Results;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Api.Endpoints.SoCDevices;

internal static class SoCDeviceHandlers
{
    internal static async Task<Ok<IReadOnlyList<SoCDeviceDto>>> ListAsync(
        ISoCDeviceQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<SoCDevice> entities = await queryHandler.ListAsync(cancellationToken);
        IReadOnlyList<SoCDeviceDto> dtos = entities.Select(SoCDeviceMapping.ToDto).ToList();
        return TypedResults.Ok(dtos);
    }

    internal static async Task<Results<Ok<SoCDeviceDto>, NotFound>> GetByIdAsync(
        int id,
        ISoCDeviceQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        SoCDevice? entity = await queryHandler.GetByIdAsync(id, cancellationToken);
        return entity is null ? TypedResults.NotFound() : TypedResults.Ok(SoCDeviceMapping.ToDto(entity));
    }

    internal static async Task<Results<Created<SoCDeviceIssuanceDto>, ValidationProblem, NotFound, ProblemHttpResult>> CreateAsync(
        CreateSoCDeviceDto dto,
        IValidator<CreateSoCDeviceDto> validator,
        ISoCDeviceService service,
        CancellationToken cancellationToken)
    {
        FluentValidation.Results.ValidationResult validation = await validator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        Result<SoCDeviceIssuanceDto> result = await service.AddAsync(dto, cancellationToken);
        if (result.IsSuccess)
        {
            return TypedResults.Created(
                ApiRouteCatalog.SoCDeviceById(result.Value.Id),
                result.Value);
        }

        if (result.IsNotFound)
            return TypedResults.NotFound();

        ResultError error = result.Error!.Value;
        var problem = ApiProblemCatalog.SoCDeviceConflict(error.Message);
        return TypedResults.Problem(
            title: problem.Title,
            detail: problem.Detail,
            statusCode: StatusCodes.Status409Conflict);
    }

    internal static async Task<Results<NoContent, NotFound>> DeleteAsync(
        int id,
        ISoCDeviceService service,
        ISoCDeviceQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        if (await queryHandler.GetByIdAsync(id, cancellationToken) is null)
            return TypedResults.NotFound();

        await service.DeleteAsync(id, cancellationToken);
        return TypedResults.NoContent();
    }
}
