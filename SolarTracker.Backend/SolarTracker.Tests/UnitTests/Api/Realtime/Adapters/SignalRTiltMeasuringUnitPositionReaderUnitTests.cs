using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Api.Realtime;
using SolarTracker.Api.Realtime.Adapters;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Realtime;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;
using SolarTracker.SoCContracts.Realtime;
using SolarTracker.SoCContracts.Realtime.Contracts.Requests;
using SolarTracker.SoCContracts.Realtime.Contracts.Responses;

namespace SolarTracker.Tests.UnitTests.Api.Realtime.Adapters;

public sealed class SignalRTiltMeasuringUnitPositionReaderUnitTests
{
    private const int InstallationSiteId = 4;
    private const int SolarPanelId = 10;
    private const string ConnectionId = "conn-soc-1";
    private static readonly Guid SolarModuleGuid = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public async Task GetCurrentPositionAsync_ShouldThrow_WhenInstallationSiteHasNoConnectedDevice()
    {
        Mock<IHubContext<SoCInterfaceHub>> hubContext = new();
        Mock<ISoCConnectionRegistry> registry = new();
        registry.Setup(x => x.GetConnectionIdByInstallationSite(InstallationSiteId))
            .Returns((string?)null);

        SignalRTiltMeasuringUnitPositionReader sut = new(
            hubContext.Object,
            registry.Object,
            NullLogger<SignalRTiltMeasuringUnitPositionReader>.Instance);
        TiltMeasuringUnit unit = new() { Id = 3, SolarPanelId = SolarPanelId, GpioPin = 17 };

        SoCDeviceNotConnectedException exception = await Assert.ThrowsAsync<SoCDeviceNotConnectedException>(
            () => sut.GetCurrentPositionAsync(unit, InstallationSiteId, SolarModuleGuid, CancellationToken.None).AsTask());

        Assert.Equal(InstallationSiteId, exception.InstallationSiteId);
    }

    [Fact]
    public async Task GetCurrentPositionAsync_ShouldUnwrapTiltReadResponseAndLogInvokeAndResponse_WhenDeviceConnected()
    {
        DateTime sampledAt = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);
        TiltReadResponse response = new(37.5d, sampledAt);

        Mock<IHubContext<SoCInterfaceHub>> hubContext = new();
        Mock<IHubClients> hubClients = new();
        Mock<ISingleClientProxy> proxy = new();
        Mock<ISoCConnectionRegistry> registry = new();
        Mock<ILogger<SignalRTiltMeasuringUnitPositionReader>> loggerMock = new();
        loggerMock.Setup(x => x.IsEnabled(It.IsAny<LogLevel>())).Returns(true);

        registry.Setup(x => x.GetConnectionIdByInstallationSite(InstallationSiteId))
            .Returns(ConnectionId);
        hubContext.SetupGet(x => x.Clients).Returns(hubClients.Object);
        hubClients.Setup(x => x.Client(ConnectionId)).Returns(proxy.Object);
        proxy.Setup(x => x.InvokeCoreAsync<TiltReadResponse>(
                SoCInterfaceHubMethods.Client.ReadTilt,
                It.Is<object?[]>(args => MatchesSolarPanelRequest(args, SolarPanelId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        SignalRTiltMeasuringUnitPositionReader sut = new(hubContext.Object, registry.Object, loggerMock.Object);
        TiltMeasuringUnit unit = new() { Id = 3, SolarPanelId = SolarPanelId, GpioPin = 17 };

        TiltMeasurement measurement = await sut.GetCurrentPositionAsync(
            unit,
            InstallationSiteId,
            SolarModuleGuid,
            CancellationToken.None);

        Assert.Equal(37.5d, measurement.Degrees);
        Assert.Equal(sampledAt, measurement.Timestamp);

        VerifyInformationLogged(loggerMock, expectedEventId: 3201);
        VerifyInformationLogged(loggerMock, expectedEventId: 3202);
    }

    private static bool MatchesSolarPanelRequest(object?[] args, int expectedSolarPanelId) =>
        args.Length == 1
        && args[0] is SolarPanelHardwareRequest request
        && request.SolarPanelId == expectedSolarPanelId;

    private static void VerifyInformationLogged<T>(Mock<ILogger<T>> loggerMock, int expectedEventId)
    {
        loggerMock.Verify(x => x.Log(
                LogLevel.Information,
                It.Is<EventId>(eid => eid.Id == expectedEventId),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
