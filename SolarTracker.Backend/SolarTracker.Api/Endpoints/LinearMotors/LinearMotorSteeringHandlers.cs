using System.Globalization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;
using SolarTracker.Api.Errors;
using SolarTracker.Api.Logging;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Realtime;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Api.Endpoints.LinearMotors;

internal static class LinearMotorSteeringHandlers
{
    internal static Task<Results<NoContent, NotFound, ProblemHttpResult>> MoveUpAsync(
        int id,
        ILinearMotorQueryHandler queryHandler,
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
            static (motor, panel, receiver, token) =>
                motor.MoveUpAsync(receiver, panel.InstallationSiteId, panel.SolarModuleGuid, token),
            cancellationToken);

    internal static Task<Results<NoContent, NotFound, ProblemHttpResult>> MoveDownAsync(
        int id,
        ILinearMotorQueryHandler queryHandler,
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
            static (motor, panel, receiver, token) =>
                motor.MoveDownAsync(receiver, panel.InstallationSiteId, panel.SolarModuleGuid, token),
            cancellationToken);

    internal static async Task<Results<NoContent, NotFound, ProblemHttpResult>> StopAsync(
        int id,
        ILinearMotorQueryHandler queryHandler,
        ISteeringCommandReceiver steeringCommandReceiver,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        SolarPanel? panel = await queryHandler.GetOwningSolarPanelAsync(id, cancellationToken);
        LinearMotor? motor = panel?.LinearMotors.FirstOrDefault(motor => motor.Id == id);
        if (panel is null || motor is null)
            return TypedResults.NotFound();

        return await DispatchAsync(
            id,
            loggerFactory,
            "stop",
            () => motor.StopAsync(steeringCommandReceiver, panel.InstallationSiteId, panel.SolarModuleGuid, cancellationToken));
    }

    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> SendMoveCommandAsync(
        int id,
        ILinearMotorQueryHandler queryHandler,
        ISteeringCommandReceiver steeringCommandReceiver,
        ILinearMotorCommandRateLimiter rateLimiter,
        ILoggerFactory loggerFactory,
        HttpContext httpContext,
        string command,
        Func<LinearMotor, SolarPanel, ISteeringCommandReceiver, CancellationToken, Task> sendAsync,
        CancellationToken cancellationToken)
    {
        SolarPanel? panel = await queryHandler.GetOwningSolarPanelAsync(id, cancellationToken);
        LinearMotor? motor = panel?.LinearMotors.FirstOrDefault(motor => motor.Id == id);
        if (panel is null || motor is null)
            return TypedResults.NotFound();

        LinearMotorCommandRateLimitLease lease = rateLimiter.TryAcquire(id);
        if (!lease.IsAcquired)
            return RateLimited(lease, httpContext);

        return await DispatchAsync(
            id,
            loggerFactory,
            command,
            () => sendAsync(motor, panel, steeringCommandReceiver, cancellationToken));
    }

    private static Results<NoContent, NotFound, ProblemHttpResult> RateLimited(
        LinearMotorCommandRateLimitLease lease,
        HttpContext httpContext)
    {
        int retryAfterSeconds = Math.Max(1, (int)Math.Ceiling(lease.RetryAfter.TotalSeconds));
        httpContext.Response.Headers.RetryAfter = retryAfterSeconds.ToString(CultureInfo.InvariantCulture);
        var problem = ApiProblemCatalog.LinearMotorCommandRateLimited(retryAfterSeconds);
        return TypedResults.Problem(
            title: problem.Title,
            detail: problem.Detail,
            statusCode: StatusCodes.Status429TooManyRequests);
    }

    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> DispatchAsync(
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
            ILogger logger = loggerFactory.CreateLogger(typeof(LinearMotorSteeringHandlers).FullName!);
            ApiLog.LinearMotorCommandConflict(logger, command, id, ex.Message);
            var problem = ApiProblemCatalog.LinearMotorCommandFailed(ex.Message);
            return TypedResults.Problem(
                title: problem.Title,
                detail: problem.Detail,
                statusCode: StatusCodes.Status409Conflict);
        }
    }
}
