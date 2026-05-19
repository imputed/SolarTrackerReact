using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Api.Endpoints.SolarPanels;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Results;

namespace SolarTracker.Tests.UnitTests.Api.Endpoints.SolarPanels;

public sealed class SolarPanelHandlersMoveToOptimumUnitTests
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
}
