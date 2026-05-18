using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Api.Endpoints.LinearMotors;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Realtime;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Api.Endpoints.LinearMotors;

public sealed class LinearMotorSteeringHandlersUnitTests
{
    private const int InstallationSiteId = 4;
    private const int SolarPanelId = 20;
    private const int LinearMotorId = 7;
    private static readonly Guid SolarModuleGuid = Guid.Parse("d2e9c729-7efb-4b11-bd01-7cb68e21c2e0");

    [Fact]
    public async Task MoveUpAsync_ShouldReturnNotFound_WhenMotorDoesNotExist()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ILinearMotorQueryHandler> queryHandler = new();
        Mock<ISteeringCommandReceiver> receiver = new();
        Mock<ILoggerFactory> loggerFactory = new();
        queryHandler.Setup(x => x.GetOwningSolarPanelAsync(LinearMotorId, cancellationToken))
            .ReturnsAsync((SolarPanel?)null);

        var result = await LinearMotorSteeringHandlers.MoveUpAsync(
            LinearMotorId,
            queryHandler.Object,
            receiver.Object,
            new FixedRateLimiter(LinearMotorCommandRateLimitLease.Acquired()),
            loggerFactory.Object,
            new DefaultHttpContext(),
            cancellationToken);

        Assert.IsType<NotFound>(result.Result);
        receiver.Verify(
            x => x.MoveUpAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<Guid>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task MoveUpAsync_ShouldSendCommandWithOwningPanelGuid_WhenMotorExists()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        SolarPanel panel = CreatePanel();
        Mock<ILinearMotorQueryHandler> queryHandler = new();
        Mock<ISteeringCommandReceiver> receiver = new();
        Mock<ILoggerFactory> loggerFactory = new();
        queryHandler.Setup(x => x.GetOwningSolarPanelAsync(LinearMotorId, cancellationToken))
            .ReturnsAsync(panel);

        var result = await LinearMotorSteeringHandlers.MoveUpAsync(
            LinearMotorId,
            queryHandler.Object,
            receiver.Object,
            new FixedRateLimiter(LinearMotorCommandRateLimitLease.Acquired()),
            loggerFactory.Object,
            new DefaultHttpContext(),
            cancellationToken);

        Assert.IsType<NoContent>(result.Result);
        receiver.Verify(
            x => x.MoveUpAsync(
                InstallationSiteId,
                SolarPanelId,
                SolarModuleGuid,
                LinearMotorId,
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task MoveDownAsync_ShouldReturnTooManyRequests_WhenMoveCommandIsRateLimited()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        SolarPanel panel = CreatePanel();
        Mock<ILinearMotorQueryHandler> queryHandler = new();
        Mock<ISteeringCommandReceiver> receiver = new();
        Mock<ILoggerFactory> loggerFactory = new();
        DefaultHttpContext httpContext = new();
        queryHandler.Setup(x => x.GetOwningSolarPanelAsync(LinearMotorId, cancellationToken))
            .ReturnsAsync(panel);

        var result = await LinearMotorSteeringHandlers.MoveDownAsync(
            LinearMotorId,
            queryHandler.Object,
            receiver.Object,
            new FixedRateLimiter(LinearMotorCommandRateLimitLease.Rejected(TimeSpan.FromMilliseconds(750))),
            loggerFactory.Object,
            httpContext,
            cancellationToken);

        ProblemHttpResult problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(StatusCodes.Status429TooManyRequests, problem.StatusCode);
        Assert.Equal("Linear motor command rate limited", problem.ProblemDetails.Title);
        Assert.Equal("1", httpContext.Response.Headers.RetryAfter);
        receiver.Verify(
            x => x.MoveDownAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<Guid>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task StopAsync_ShouldReturnConflict_WhenNoSoCDeviceIsConnected()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        SolarPanel panel = CreatePanel();
        Mock<ILinearMotorQueryHandler> queryHandler = new();
        Mock<ISteeringCommandReceiver> receiver = new();
        Mock<ILoggerFactory> loggerFactory = new();
        loggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>()))
            .Returns((ILogger)NullLogger.Instance);
        queryHandler.Setup(x => x.GetOwningSolarPanelAsync(LinearMotorId, cancellationToken))
            .ReturnsAsync(panel);
        receiver.Setup(x => x.StopAsync(
                InstallationSiteId,
                SolarPanelId,
                SolarModuleGuid,
                LinearMotorId,
                cancellationToken))
            .Returns(ValueTask.FromException(new SoCDeviceNotConnectedException(InstallationSiteId)));

        var result = await LinearMotorSteeringHandlers.StopAsync(
            LinearMotorId,
            queryHandler.Object,
            receiver.Object,
            loggerFactory.Object,
            cancellationToken);

        ProblemHttpResult problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(StatusCodes.Status409Conflict, problem.StatusCode);
        Assert.Equal("Linear motor command failed", problem.ProblemDetails.Title);
    }

    private static SolarPanel CreatePanel() =>
        new()
        {
            Id = SolarPanelId,
            InstallationSiteId = InstallationSiteId,
            SolarModuleGuid = SolarModuleGuid,
            LinearMotors =
            [
                new()
                {
                    Id = LinearMotorId,
                    SolarPanelId = SolarPanelId,
                    MoveUpGpioPin = 17,
                    MoveDownGpioPin = 18,
                },
            ],
        };

    private sealed class FixedRateLimiter(LinearMotorCommandRateLimitLease result)
        : ILinearMotorCommandRateLimiter
    {
        public LinearMotorCommandRateLimitLease TryAcquire(int linearMotorId) => result;
    }
}
