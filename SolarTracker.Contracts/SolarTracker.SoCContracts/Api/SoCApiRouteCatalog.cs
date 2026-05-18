namespace SolarTracker.SoCContracts.Api;

public static class SoCApiRouteCatalog
{
    public const string SoCInterfaceHubPath = "/hubs/soc-interface";
    public const string SoCPairingsPath = "/api/v1/soc-pairings";
    public const string SoCPairingStartPath = SoCPairingsPath + "/start";
    public const string SoCPairingTokenPath = SoCPairingsPath + "/token";
    public const string SoCHardwareTypesPath = "/api/v1/soc/hardware-types";
}
