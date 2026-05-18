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
using SolarTracker.SoCContracts.Realtime.Contracts.Enums;
using SolarTracker.SoCContracts.Realtime.Contracts.Requests;
using SolarTracker.SoCContracts.Realtime.Contracts.Responses;

namespace SolarTracker.Tests.UnitTests.Api.Realtime.Adapters;

public sealed class SignalRPanelInstrumentationReaderUnitTests
{
    private const int InstallationSiteId = 4;
    private const int SolarPanelId = 10;
    private const string ConnectionId = "conn-soc-1";

    [Fact]
    public async Task ReadAsync_ShouldThrow_WhenInstallationSiteHasNoConnectedDevice()
    {
        Mock<IHubContext<SoCInterfaceHub>> hubContext = new();
        Mock<ISoCConnectionRegistry> registry = new();
        registry.Setup(x => x.GetConnectionIdByInstallationSite(InstallationSiteId))
            .Returns((string?)null);

        SignalRPanelInstrumentationReader sut = new(
            hubContext.Object,
            registry.Object,
            NullLogger<SignalRPanelInstrumentationReader>.Instance);
        SolarPanel panel = BuildPanel();

        SoCDeviceNotConnectedException exception = await Assert.ThrowsAsync<SoCDeviceNotConnectedException>(
            () => sut.ReadAsync(panel, CancellationToken.None).AsTask());

        Assert.Equal(InstallationSiteId, exception.InstallationSiteId);
    }

    [Fact]
    public async Task ReadAsync_ShouldUnwrapResponseAndLogInvokeAndResponse_WhenDeviceConnected()
    {
        DateTime sampledAt = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);
        ReadPanelInstrumentationResponse response = new(
            Status: PanelInstrumentationSampleStatus.Complete,
            TiltDegrees: 37.5d,
            CurrentMilliamps: 1250d,
            TimestampUtc: sampledAt);

        Mock<IHubContext<SoCInterfaceHub>> hubContext = new();
        Mock<IHubClients> hubClients = new();
        Mock<ISingleClientProxy> proxy = new();
        Mock<ISoCConnectionRegistry> registry = new();
        Mock<ILogger<SignalRPanelInstrumentationReader>> loggerMock = new();
        loggerMock.Setup(x => x.IsEnabled(It.IsAny<LogLevel>())).Returns(true);

        registry.Setup(x => x.GetConnectionIdByInstallationSite(InstallationSiteId))
            .Returns(ConnectionId);
        hubContext.SetupGet(x => x.Clients).Returns(hubClients.Object);
        hubClients.Setup(x => x.Client(ConnectionId)).Returns(proxy.Object);
        proxy.Setup(x => x.InvokeCoreAsync<ReadPanelInstrumentationResponse>(
                SoCInterfaceHubMethods.Client.ReadPanelInstrumentation,
                It.Is<object?[]>(args => MatchesExpectedRequest(args)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        SignalRPanelInstrumentationReader sut = new(hubContext.Object, registry.Object, loggerMock.Object);
        SolarPanel panel = BuildPanel();

        PanelInstrumentationReadResult result = await sut.ReadAsync(panel, CancellationToken.None);

        Assert.True(result.IsComplete);
        Assert.Equal(37.5d, result.TiltDegrees);
        Assert.Equal(1250d, result.CurrentMilliamps);
        Assert.Equal(sampledAt, result.TimestampUtc);

        VerifyInformationLogged(loggerMock, expectedEventId: 3201);
        VerifyInformationLogged(loggerMock, expectedEventId: 3202);
    }

    private static SolarPanel BuildPanel()
    {
        return new SolarPanel
        {
            Id = SolarPanelId,
            InstallationSiteId = InstallationSiteId,
            TiltMeasuringUnit = new TiltMeasuringUnit { Id = 3, SolarPanelId = 10, GpioPin = 17 },
            CurrentMeasuringUnit = new CurrentMeasuringUnit { Id = 4, SolarPanelId = 10, GpioPin = 18 },
        };
    }

    private static bool MatchesExpectedRequest(object?[] args)
    {
        return args.Length == 1
            && args[0] is ReadPanelInstrumentationRequest request
            && request.InstallationSiteId == InstallationSiteId
            && request.SolarPanelId == SolarPanelId;
    }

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
