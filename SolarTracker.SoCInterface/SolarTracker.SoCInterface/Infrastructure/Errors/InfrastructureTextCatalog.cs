namespace SolarTracker.SoCInterface.Infrastructure.Errors;

internal static class InfrastructureTextCatalog
{
    internal const string PwmPeriodMustBeGreaterThanZero = "PWM period must be greater than zero.";

    internal const string PairingResponseEmpty =
        "Backend returned an empty body for a SoC device pairing request; the response cannot be processed.";

    internal const string HardwareTypeCatalogResponseEmpty =
        "Backend returned an empty body for the hardware type catalog; the response cannot be processed.";

    internal const string DeviceTokenStorePathMissing =
        "SoCInterface:DeviceTokenStorePath is not configured; the device token cannot be persisted.";
}
