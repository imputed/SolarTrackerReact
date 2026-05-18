using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using SolarTracker.Api.Realtime.Logging;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Realtime;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;
using SolarTracker.SoCContracts.Realtime;
using SolarTracker.SoCContracts.Realtime.Contracts.Enums;
using SolarTracker.SoCContracts.Realtime.Contracts.Requests;
using SolarTracker.SoCContracts.Realtime.Contracts.Responses;

namespace SolarTracker.Api.Realtime.Adapters;

internal sealed class SignalRPanelInstrumentationReader(
    IHubContext<SoCInterfaceHub> hubContext,
    ISoCConnectionRegistry registry,
    ILogger<SignalRPanelInstrumentationReader> logger) : IPanelInstrumentationReader
{
    public async ValueTask<PanelInstrumentationReadResult> ReadAsync(SolarPanel panel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(panel);

        string connectionId = registry.GetConnectionIdByInstallationSite(panel.InstallationSiteId)
            ?? throw new SoCDeviceNotConnectedException(panel.InstallationSiteId);

        var request = new ReadPanelInstrumentationRequest(
            panel.InstallationSiteId,
            panel.Id,
            panel.SolarModuleGuid);

        RealtimeLog.BackendQueryInvoked(
            logger,
            SoCInterfaceHubMethods.Client.ReadPanelInstrumentation,
            panel.InstallationSiteId,
            request);

        ReadPanelInstrumentationResponse response = await hubContext.Clients
            .Client(connectionId)
            .InvokeAsync<ReadPanelInstrumentationResponse>(
                SoCInterfaceHubMethods.Client.ReadPanelInstrumentation,
                request,
                cancellationToken)
            .ConfigureAwait(false);

        RealtimeLog.BackendQueryResponseReceived(
            logger,
            SoCInterfaceHubMethods.Client.ReadPanelInstrumentation,
            panel.InstallationSiteId,
            response);

        return Map(response);
    }

    private static PanelInstrumentationReadResult Map(ReadPanelInstrumentationResponse response)
    {
        ValidateWireContract(response);
        bool isComplete = response.Status == PanelInstrumentationSampleStatus.Complete;
        return new PanelInstrumentationReadResult(
            isComplete,
            response.TiltDegrees,
            response.CurrentMilliamps,
            response.TimestampUtc);
    }

    private static void ValidateWireContract(ReadPanelInstrumentationResponse r)
    {
        switch (r.Status)
        {
            case PanelInstrumentationSampleStatus.Complete:
                if (r.TiltDegrees is null || r.CurrentMilliamps is null)
                {
                    throw new InvalidDataException(
                        SoCAdapterTextCatalog.PanelInstrumentationWireCompleteRequiresBothValues(
                            r.TiltDegrees,
                            r.CurrentMilliamps));
                }

                break;
            case PanelInstrumentationSampleStatus.PartialTiltOnly:
                if (r.TiltDegrees is null || r.CurrentMilliamps is not null)
                {
                    throw new InvalidDataException(
                        SoCAdapterTextCatalog.PanelInstrumentationWirePartialTiltOnly());
                }

                break;
            case PanelInstrumentationSampleStatus.PartialCurrentOnly:
                if (r.CurrentMilliamps is null || r.TiltDegrees is not null)
                {
                    throw new InvalidDataException(
                        SoCAdapterTextCatalog.PanelInstrumentationWirePartialCurrentOnly());
                }

                break;
            case PanelInstrumentationSampleStatus.Unsupported:
                if (r.TiltDegrees is not null || r.CurrentMilliamps is not null)
                {
                    throw new InvalidDataException(
                        SoCAdapterTextCatalog.PanelInstrumentationWireUnsupported());
                }

                break;
            default:
                throw new InvalidDataException(
                    SoCAdapterTextCatalog.PanelInstrumentationWireUnknownStatus(r.Status));
        }
    }
}
