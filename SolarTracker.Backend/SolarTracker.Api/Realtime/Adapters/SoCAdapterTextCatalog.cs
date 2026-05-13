using System.Globalization;
using SolarTracker.Application.Realtime.Contracts;

namespace SolarTracker.Api.Realtime.Adapters;

internal static class SoCAdapterTextCatalog
{
    private const string PanelInstrumentationRequiresBothMeasuringUnitsMessage =
        "Panel instrumentation requires both tilt and current measuring units.";
    private const string PanelInstrumentationWireCompleteRequiresBothValuesTemplate =
        "Invalid SoC response: status Complete but tilt={0} current={1}.";
    private const string PanelInstrumentationWirePartialTiltOnlyMessage =
        "Invalid SoC response: status PartialTiltOnly requires tilt and null current.";
    private const string PanelInstrumentationWirePartialCurrentOnlyMessage =
        "Invalid SoC response: status PartialCurrentOnly requires current and null tilt.";
    private const string PanelInstrumentationWireUnsupportedMessage =
        "Invalid SoC response: status Unsupported requires both measurements null.";
    private const string PanelInstrumentationWireUnknownStatusTemplate =
        "Invalid SoC response: unknown status {0}.";

    internal static string PanelInstrumentationRequiresBothMeasuringUnits() =>
        PanelInstrumentationRequiresBothMeasuringUnitsMessage;

    internal static string PanelInstrumentationWireCompleteRequiresBothValues(
        double? tiltDegrees,
        double? currentMilliamps) =>
        string.Format(
            CultureInfo.InvariantCulture,
            PanelInstrumentationWireCompleteRequiresBothValuesTemplate,
            tiltDegrees,
            currentMilliamps);

    internal static string PanelInstrumentationWirePartialTiltOnly() =>
        PanelInstrumentationWirePartialTiltOnlyMessage;

    internal static string PanelInstrumentationWirePartialCurrentOnly() =>
        PanelInstrumentationWirePartialCurrentOnlyMessage;

    internal static string PanelInstrumentationWireUnsupported() =>
        PanelInstrumentationWireUnsupportedMessage;

    internal static string PanelInstrumentationWireUnknownStatus(PanelInstrumentationSampleStatus status) =>
        string.Format(CultureInfo.InvariantCulture, PanelInstrumentationWireUnknownStatusTemplate, status);
}
