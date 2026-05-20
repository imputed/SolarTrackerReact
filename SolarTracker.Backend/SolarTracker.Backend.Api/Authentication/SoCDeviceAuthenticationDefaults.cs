namespace SolarTracker.Api.Authentication;

internal static class SoCDeviceAuthenticationDefaults
{
    public const string AuthenticationScheme = "SoCDevice";

    private const string AuthorizationHeaderNameValue = "Authorization";
    private const string BearerPrefixValue = "Bearer ";
    private const string AccessTokenQueryParameterValue = "access_token";

    internal static string AuthorizationHeaderName() =>
        AuthorizationHeaderNameValue;

    internal static string BearerPrefix() =>
        BearerPrefixValue;

    internal static string AccessTokenQueryParameter() =>
        AccessTokenQueryParameterValue;
}
