using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Api.Realtime;
using SolarTracker.Api.Realtime.Adapters;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Realtime;
using SolarTracker.Application.Realtime.Contracts;

namespace SolarTracker.Tests.UnitTests.Api.Realtime.Adapters;

public sealed class SignalRSteeringCommandReceiverUnitTests
{
    private const int InstallationSiteId = 4;
    private const string ConnectionId = "conn-soc-1";

    [Fact]
    public async Task MoveUpAsync_ShouldThrow_WhenInstallationSiteHasNoConnectedDevice()
    {
        Mock<IHubContext<SoCInterfaceHub>> hubContext = new();
        Mock<ISoCConnectionRegistry> registry = new();
        registry.Setup(x => x.GetConnectionIdByInstallationSite(InstallationSiteId))
            .Returns((string?)null);

        SignalRSteeringCommandReceiver sut = new(
            hubContext.Object,
            registry.Object,
            NullLogger<SignalRSteeringCommandReceiver>.Instance);

        SoCDeviceNotConnectedException exception = await Assert.ThrowsAsync<SoCDeviceNotConnectedException>(
            () => sut.MoveUpAsync(InstallationSiteId, 17, 18, CancellationToken.None).AsTask());

        Assert.Equal(InstallationSiteId, exception.InstallationSiteId);
    }

    [Theory]
    [InlineData(SoCInterfaceHubMethods.Client.MoveUp, "up")]
    [InlineData(SoCInterfaceHubMethods.Client.MoveDown, "down")]
    [InlineData(SoCInterfaceHubMethods.Client.Stop, "stop")]
    public async Task SteeringCalls_ShouldDispatchPayloadToConnectionAndLogCommandSent_WhenDeviceConnected(string expectedMethod, string direction)
    {
        Mock<IHubContext<SoCInterfaceHub>> hubContext = new();
        Mock<IHubClients> hubClients = new();
        Mock<ISingleClientProxy> proxy = new();
        Mock<ISoCConnectionRegistry> registry = new();
        Mock<ILogger<SignalRSteeringCommandReceiver>> loggerMock = new();
        loggerMock.Setup(x => x.IsEnabled(It.IsAny<LogLevel>())).Returns(true);

        registry.Setup(x => x.GetConnectionIdByInstallationSite(InstallationSiteId))
            .Returns(ConnectionId);
        hubContext.SetupGet(x => x.Clients).Returns(hubClients.Object);
        hubClients.Setup(x => x.Client(ConnectionId)).Returns(proxy.Object);
        proxy.Setup(x => x.SendCoreAsync(It.IsAny<string>(), It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        SignalRSteeringCommandReceiver sut = new(hubContext.Object, registry.Object, loggerMock.Object);
        CancellationToken cancellationToken = CancellationToken.None;

        switch (direction)
        {
            case "up":
                await sut.MoveUpAsync(InstallationSiteId, 17, 18, cancellationToken);
                break;
            case "down":
                await sut.MoveDownAsync(InstallationSiteId, 17, 18, cancellationToken);
                break;
            case "stop":
                await sut.StopAsync(InstallationSiteId, 17, 18, cancellationToken);
                break;
        }

        proxy.Verify(x => x.SendCoreAsync(
                expectedMethod,
                It.Is<object?[]>(args => MatchesPinPair(args, 17, 18)),
                cancellationToken),
            Times.Once);

        loggerMock.Verify(x => x.Log(
                LogLevel.Information,
                It.Is<EventId>(eid => eid.Id == 3200),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    private static bool MatchesPinPair(object?[] args, int expectedMoveUpPin, int expectedMoveDownPin)
    {
        return args.Length == 1
            && args[0] is SteeringPinPair pair
            && pair.MoveUpPin == expectedMoveUpPin
            && pair.MoveDownPin == expectedMoveDownPin;
    }
}
