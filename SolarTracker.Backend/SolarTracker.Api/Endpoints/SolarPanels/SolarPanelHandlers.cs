using System.Globalization;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;
using SolarTracker.Application.Interfaces.RateLimiting;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.RateLimiting;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Realtime;
using SolarTracker.Application.Mapping;
using SolarTracker.Application.Results;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.ValueObjects;
using SolarTracker.Api.Errors;
using SolarTracker.Api.Infrastructure;
using SolarTracker.Api.Logging;
using SolarTracker.Api.Routing;
using SolarTracker.Domain.Entities;
using SolarTracker.Application.Dtos.PanelInstrumentation;
using SolarTracker.Application.Dtos.SolarPanel;
using SolarTracker.Application.Analysis.SolarPanel;

namespace SolarTracker.Api.Endpoints.SolarPanels;

internal static class SolarPanelHandlers
{
    internal static Task<Results<NoContent, NotFound, ProblemHttpResult>> MoveUpAsync(
        int id,
        ISolarPanelQueryHandler queryHandler,
        ISteeringCommandReceiver steeringCommandReceiver,
        ILinearMotorCommandRateLimiter rateLimiter,
        ILoggerFactory loggerFactory,
        HttpContext httpContext,
        CancellationToken cancellationToken) =>
        SendMoveCommandAsync(
            id,
            queryHandler,
            steeringCommandReceiver,
            rateLimiter,
            loggerFactory,
            httpContext,
            "move-up",
            static (panel, receiver, token) =>
                receiver.MoveUpAsync(panel.InstallationSiteId, panel.Id, panel.SolarModuleGuid, token).AsTask(),
            cancellationToken);

    internal static Task<Results<NoContent, NotFound, ProblemHttpResult>> MoveDownAsync(
        int id,
        ISolarPanelQueryHandler queryHandler,
        ISteeringCommandReceiver steeringCommandReceiver,
        ILinearMotorCommandRateLimiter rateLimiter,
        ILoggerFactory loggerFactory,
        HttpContext httpContext,
        CancellationToken cancellationToken) =>
        SendMoveCommandAsync(
            id,
            queryHandler,
            steeringCommandReceiver,
            rateLimiter,
            loggerFactory,
            httpContext,
            "move-down",
            static (panel, receiver, token) =>
                receiver.MoveDownAsync(panel.InstallationSiteId, panel.Id, panel.SolarModuleGuid, token).AsTask(),
            cancellationToken);

    internal static async Task<Results<NoContent, NotFound, ProblemHttpResult>> StopAsync(
        int id,
        ISolarPanelQueryHandler queryHandler,
        ISteeringCommandReceiver steeringCommandReceiver,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        SolarPanel? panel = await queryHandler.GetByIdAsync(id, cancellationToken);
        if (panel is null)
            return TypedResults.NotFound();

        return await DispatchSteeringAsync(
            id,
            loggerFactory,
            "stop",
            () => steeringCommandReceiver
                .StopAsync(panel.InstallationSiteId, panel.Id, panel.SolarModuleGuid, cancellationToken)
                .AsTask());
    }

    internal static async Task<Results<NoContent, NotFound, ProblemHttpResult>> MoveToOptimumAsync(
        int id,
        ISolarPanelService service,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        Result result = await service.OptimizeAsync(id, cancellationToken);
        if (result.IsSuccess)
            return TypedResults.NoContent();

        if (result.IsNotFound)
            return TypedResults.NotFound();

        ResultError error = result.Error!.Value;
        ILogger logger = loggerFactory.CreateLogger(typeof(SolarPanelHandlers).FullName!);
        ApiLog.SolarPanelMoveToOptimumConflict(logger, id, error.Code, error.Message);
        var problem = ApiProblemCatalog.SolarPanelMovementFailed(error.Message);
        return TypedResults.Problem(
            title: problem.Title,
            detail: problem.Detail,
            statusCode: StatusCodes.Status409Conflict);
    }

    internal static async Task<Results<Ok<IReadOnlyList<SolarPanelDto>>, ValidationProblem>> AnalyzeAsync(
        SolarPanelAnalyzeRequest body,
        IValidator<SolarPanelAnalyzeRequest> validator,
        ISolarPanelQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        FluentValidation.Results.ValidationResult validation = await validator.ValidateAsync(body, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        IReadOnlyList<SolarPanel> entities = await queryHandler.AnalyzeAsync(body, cancellationToken);
        IReadOnlyList<SolarPanelDto> dtos = entities.Select(static entity => entity.ToDto()).ToList();
        return TypedResults.Ok(dtos);
    }

    internal static async Task<Results<Ok<SolarPanelDto>, NotFound>> GetByIdAsync(
        int id,
        ISolarPanelQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        SolarPanel? entity = await queryHandler.GetByIdAsync(id, cancellationToken);
        return entity is null ? TypedResults.NotFound() : TypedResults.Ok(entity.ToDto());
    }

    internal static async Task<Results<Ok<LivePanelInstrumentationDto>, NotFound, ProblemHttpResult>> ReadLiveInstrumentationAsync(
        int id,
        ISolarPanelQueryHandler queryHandler,
        IPanelInstrumentationReader reader,
        ILivePanelInstrumentationRateLimiter rateLimiter,
        ILoggerFactory loggerFactory,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        SolarPanel? panel = await queryHandler.GetByIdAsync(id, cancellationToken);
        if (panel is null)
            return TypedResults.NotFound();

        LivePanelInstrumentationRateLimitLease lease = rateLimiter.TryAcquire(panel.Id);
        if (!lease.IsAcquired)
        {
            int retryAfterSeconds = Math.Max(1, (int)Math.Ceiling(lease.RetryAfter.TotalSeconds));
            httpContext.Response.Headers.RetryAfter =
                retryAfterSeconds.ToString(CultureInfo.InvariantCulture);
            var problem = ApiProblemCatalog.SolarPanelLiveInstrumentationRateLimited(retryAfterSeconds);
            return TypedResults.Problem(
                title: problem.Title,
                detail: problem.Detail,
                statusCode: StatusCodes.Status429TooManyRequests);
        }

        try
        {
            PanelInstrumentationReadResult result = await reader.ReadAsync(panel, cancellationToken);
            return TypedResults.Ok(result.ToDto(panel.Id));
        }
        catch (SoCDeviceNotConnectedException ex)
        {
            ILogger logger = loggerFactory.CreateLogger(typeof(SolarPanelHandlers).FullName!);
            ApiLog.SolarPanelLiveInstrumentationConflict(logger, id, ex.Message);
            var problem = ApiProblemCatalog.SolarPanelLiveInstrumentationFailed(ex.Message);
            return TypedResults.Problem(
                title: problem.Title,
                detail: problem.Detail,
                statusCode: StatusCodes.Status409Conflict);
        }
    }

    internal static async Task<Results<Created<SolarPanelDto>, ValidationProblem, ProblemHttpResult>> CreateAsync(
        CreateSolarPanelDto dto,
        IValidator<CreateSolarPanelDto> validator,
        ISolarPanelService service,
        ISolarPanelQueryHandler queryHandler,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        FluentValidation.Results.ValidationResult validation = await validator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        int newId = await service.AddAsync(dto, cancellationToken);
        SolarPanel? created = await queryHandler.GetByIdAsync(newId, cancellationToken);
        if (created is null)
        {
            ILogger logger = loggerFactory.CreateLogger(typeof(SolarPanelHandlers).FullName!);
            ApiLog.CreatePersistenceReadFailed(logger, ApiProblemCatalog.SolarPanelEntityName, newId);
            var problem = ApiProblemCatalog.SolarPanelPersistenceFailed(newId);
            return TypedResults.Problem(
                title: problem.Title,
                detail: problem.Detail,
                statusCode: StatusCodes.Status500InternalServerError);
        }

        return TypedResults.Created(ApiRouteCatalog.SolarPanelById(newId), created.ToDto());
    }

    internal static async Task<Results<NoContent, NotFound, ValidationProblem>> PutAsync(
        int id,
        UpdateSolarPanelDto dto,
        IValidator<UpdateSolarPanelDto> validator,
        ISolarPanelService service,
        ISolarPanelQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        if (id != dto.Id)
            return TypedResults.ValidationProblem(ApiProblemCatalog.RouteIdMustEqualBodyId());

        FluentValidation.Results.ValidationResult validation = await validator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return validation.ToValidationProblem();

        if (await queryHandler.GetByIdAsync(id, cancellationToken) is null)
            return TypedResults.NotFound();

        await service.UpdateAsync(dto, cancellationToken);
        return TypedResults.NoContent();
    }

    internal static async Task<Results<NoContent, NotFound>> DeleteAsync(
        int id,
        ISolarPanelService service,
        ISolarPanelQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        if (await queryHandler.GetByIdAsync(id, cancellationToken) is null)
            return TypedResults.NotFound();

        await service.DeleteAsync(id, cancellationToken);
        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> SendMoveCommandAsync(
        int id,
        ISolarPanelQueryHandler queryHandler,
        ISteeringCommandReceiver steeringCommandReceiver,
        ILinearMotorCommandRateLimiter rateLimiter,
        ILoggerFactory loggerFactory,
        HttpContext httpContext,
        string command,
        Func<SolarPanel, ISteeringCommandReceiver, CancellationToken, Task> sendAsync,
        CancellationToken cancellationToken)
    {
        SolarPanel? panel = await queryHandler.GetByIdAsync(id, cancellationToken);
        if (panel is null)
            return TypedResults.NotFound();

        LinearMotorCommandRateLimitLease lease = rateLimiter.TryAcquire(panel.Id);
        if (!lease.IsAcquired)
        {
            int retryAfterSeconds = Math.Max(1, (int)Math.Ceiling(lease.RetryAfter.TotalSeconds));
            httpContext.Response.Headers.RetryAfter =
                retryAfterSeconds.ToString(CultureInfo.InvariantCulture);
            var rateLimitProblem = ApiProblemCatalog.LinearMotorCommandRateLimited(retryAfterSeconds);
            return TypedResults.Problem(
                title: rateLimitProblem.Title,
                detail: rateLimitProblem.Detail,
                statusCode: StatusCodes.Status429TooManyRequests);
        }

        return await DispatchSteeringAsync(
            panel.Id,
            loggerFactory,
            command,
            () => sendAsync(panel, steeringCommandReceiver, cancellationToken));
    }

    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> DispatchSteeringAsync(
        int id,
        ILoggerFactory loggerFactory,
        string command,
        Func<Task> sendAsync)
    {
        try
        {
            await sendAsync();
            return TypedResults.NoContent();
        }
        catch (SoCDeviceNotConnectedException ex)
        {
            ILogger logger = loggerFactory.CreateLogger(typeof(SolarPanelHandlers).FullName!);
            ApiLog.LinearMotorCommandConflict(logger, command, id, ex.Message);
            var problem = ApiProblemCatalog.LinearMotorCommandFailed(ex.Message);
            return TypedResults.Problem(
                title: problem.Title,
                detail: problem.Detail,
                statusCode: StatusCodes.Status409Conflict);
        }
    }
}
