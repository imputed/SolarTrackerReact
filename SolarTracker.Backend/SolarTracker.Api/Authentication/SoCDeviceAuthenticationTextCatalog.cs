namespace SolarTracker.Api.Authentication;

internal static class SoCDeviceAuthenticationTextCatalog
{
    private const string UnknownTokenReasonValue = "unknown-token";
    private const string InvalidTokenFailureMessageValue = "Invalid SoC device token.";

    internal static string UnknownTokenReason() =>
        UnknownTokenReasonValue;

    internal static string InvalidTokenFailureMessage() =>
        InvalidTokenFailureMessageValue;
}
