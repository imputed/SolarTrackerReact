using Microsoft.AspNetCore.Authentication;

namespace SolarTracker.Api.Authentication;

internal static class SoCDeviceAuthenticationExtensions
{
    public static AuthenticationBuilder AddSoCDevice(
        this AuthenticationBuilder builder,
        Action<SoCDeviceAuthenticationOptions>? configureOptions = null) =>
        builder.AddScheme<SoCDeviceAuthenticationOptions, SoCDeviceAuthenticationHandler>(
            SoCDeviceAuthenticationDefaults.AuthenticationScheme,
            configureOptions);
}
