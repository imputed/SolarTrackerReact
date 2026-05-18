using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Api.Endpoints.SolarPanels;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Realtime;
using SolarTracker.Application.Results;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Api.Endpoints.SolarPanels;

public sealed class SolarPanelHandlersUnitTests
{
    [Fact]
    public async Task MoveToOptimumAsync_ShouldReturnNoContent_WhenServiceSucceeds()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISolarPanelService> service = new();
        Mock<ILoggerFactory> loggerFactory = new();
        loggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>()))
            .Returns((ILogger)NullLogger.Instance);
        service.Setup(x => x.OptimizeAsync(7, cancellationToken))
            .ReturnsAsync(Result.Success());

        var result = await SolarPanelHandlers.MoveToOptimumAsync(
            7,
            service.Object,
            loggerFactory.Object,
            cancellationToken);

        Assert.IsType<NoContent>(result.Result);
    }

    [Fact]
    public async Task MoveToOptimumAsync_ShouldReturnNotFound_WhenServiceReturnsNotFound()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISolarPanelService> service = new();
        Mock<ILoggerFactory> loggerFactory = new();
        loggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>()))
            .Returns((ILogger)NullLogger.Instance);
        service.Setup(x => x.OptimizeAsync(7, cancellationToken))
            .ReturnsAsync(Result.NotFound("solar-panel-not-found", "Solar panel 7 was not found."));

        var result = await SolarPanelHandlers.MoveToOptimumAsync(
            7,
            service.Object,
            loggerFactory.Object,
            cancellationToken);

        Assert.IsType<NotFound>(result.Result);
    }

    [Fact]
    public async Task MoveToOptimumAsync_ShouldReturnConflictProblem_WhenServiceReturnsFailure()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISolarPanelService> service = new();
        Mock<ILoggerFactory> loggerFactory = new();
        loggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>()))
            .Returns((ILogger)NullLogger.Instance);
        service.Setup(x => x.OptimizeAsync(7, cancellationToken))
            .ReturnsAsync(
                Result.Failure(
                    "solar-panel-threshold-not-met",
                    "Solar panel 7 did not reach the configured threshold in the allowed number of steps."));

        var result = await SolarPanelHandlers.MoveToOptimumAsync(
            7,
            service.Object,
            loggerFactory.Object,
            cancellationToken);

        ProblemHttpResult problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(StatusCodes.Status409Conflict, problem.StatusCode);
        Assert.Equal("Solar panel movement failed", problem.ProblemDetails.Title);
    }

    [Fact]
    public async Task ReadLiveInstrumentationAsync_ShouldReturnNotFound_WhenPanelDoesNotExist()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISolarPanelQueryHandler> queryHandler = new();
        Mock<IPanelInstrumentationReader> reader = new();
        Mock<ILoggerFactory> loggerFactory = new();
        queryHandler.Setup(x => x.GetByIdAsync(7, cancellationToken))
            .ReturnsAsync((SolarPanel?)null);

        var result = await SolarPanelHandlers.ReadLiveInstrumentationAsync(
            7,
            queryHandler.Object,
            reader.Object,
            new FixedRateLimiter(LivePanelInstrumentationRateLimitLease.Acquired()),
            loggerFactory.Object,
            new DefaultHttpContext(),
            cancellationToken);

        Assert.IsType<NotFound>(result.Result);
        reader.Verify(x => x.ReadAsync(It.IsAny<SolarPanel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ReadLiveInstrumentationAsync_ShouldReturnFreshMeasurement_WhenPanelExists()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        DateTime timestampUtc = new(2026, 5, 18, 12, 30, 0, DateTimeKind.Utc);
        SolarPanel panel = new() { Id = 7, InstallationSiteId = 4 };
        Mock<ISolarPanelQueryHandler> queryHandler = new();
        Mock<IPanelInstrumentationReader> reader = new();
        Mock<ILoggerFactory> loggerFactory = new();
        queryHandler.Setup(x => x.GetByIdAsync(7, cancellationToken))
            .ReturnsAsync(panel);
        reader.Setup(x => x.ReadAsync(panel, cancellationToken))
            .ReturnsAsync(new PanelInstrumentationReadResult(true, 31.5d, 840d, timestampUtc));

        var result = await SolarPanelHandlers.ReadLiveInstrumentationAsync(
            7,
            queryHandler.Object,
            reader.Object,
            new FixedRateLimiter(LivePanelInstrumentationRateLimitLease.Acquired()),
            loggerFactory.Object,
            new DefaultHttpContext(),
            cancellationToken);

        Ok<SolarTracker.Application.Dtos.PanelInstrumentation.LivePanelInstrumentationDto> ok =
            Assert.IsType<Ok<SolarTracker.Application.Dtos.PanelInstrumentation.LivePanelInstrumentationDto>>(
                result.Result);
        Assert.NotNull(ok.Value);
        Assert.Equal(7, ok.Value.SolarPanelId);
        Assert.True(ok.Value.IsComplete);
        Assert.Equal(31.5d, ok.Value.TiltDegrees);
        Assert.Equal(840d, ok.Value.CurrentMilliamps);
        Assert.Equal(timestampUtc, ok.Value.TimestampUtc);
    }

    [Fact]
    public async Task ReadLiveInstrumentationAsync_ShouldReturnConflict_WhenNoSoCDeviceIsConnected()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        SolarPanel panel = new() { Id = 7, InstallationSiteId = 4 };
        Mock<ISolarPanelQueryHandler> queryHandler = new();
        Mock<IPanelInstrumentationReader> reader = new();
        Mock<ILoggerFactory> loggerFactory = new();
        loggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>()))
            .Returns((ILogger)NullLogger.Instance);
        queryHandler.Setup(x => x.GetByIdAsync(7, cancellationToken))
            .ReturnsAsync(panel);
        reader.Setup(x => x.ReadAsync(panel, cancellationToken))
            .ThrowsAsync(new SoCDeviceNotConnectedException(4));

        var result = await SolarPanelHandlers.ReadLiveInstrumentationAsync(
            7,
            queryHandler.Object,
            reader.Object,
            new FixedRateLimiter(LivePanelInstrumentationRateLimitLease.Acquired()),
            loggerFactory.Object,
            new DefaultHttpContext(),
            cancellationToken);

        ProblemHttpResult problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(StatusCodes.Status409Conflict, problem.StatusCode);
        Assert.Equal("Live panel instrumentation failed", problem.ProblemDetails.Title);
    }

    [Fact]
    public async Task ReadLiveInstrumentationAsync_ShouldReturnTooManyRequests_WhenPanelIsRateLimited()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        SolarPanel panel = new() { Id = 7, InstallationSiteId = 4 };
        Mock<ISolarPanelQueryHandler> queryHandler = new();
        Mock<IPanelInstrumentationReader> reader = new();
        Mock<ILoggerFactory> loggerFactory = new();
        DefaultHttpContext httpContext = new();
        queryHandler.Setup(x => x.GetByIdAsync(7, cancellationToken))
            .ReturnsAsync(panel);

        var result = await SolarPanelHandlers.ReadLiveInstrumentationAsync(
            7,
            queryHandler.Object,
            reader.Object,
            new FixedRateLimiter(LivePanelInstrumentationRateLimitLease.Rejected(TimeSpan.FromMilliseconds(750))),
            loggerFactory.Object,
            httpContext,
            cancellationToken);

        ProblemHttpResult problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(StatusCodes.Status429TooManyRequests, problem.StatusCode);
        Assert.Equal("Live panel instrumentation rate limited", problem.ProblemDetails.Title);
        Assert.Equal("1", httpContext.Response.Headers.RetryAfter);
        reader.Verify(x => x.ReadAsync(It.IsAny<SolarPanel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private sealed class FixedRateLimiter(LivePanelInstrumentationRateLimitLease result)
        : ILivePanelInstrumentationRateLimiter
    {
        public LivePanelInstrumentationRateLimitLease TryAcquire(int solarPanelId) => result;
    }
}
