using System.Globalization;
using System.Security.Claims;
using SolarTracker.Application.Authentication;

namespace SolarTracker.Api.Authentication;

internal static class SoCDevicePrincipalExtensions
{
    public static bool TryGetSoCDeviceId(this ClaimsPrincipal? principal, out int deviceId) =>
        TryGetIntClaim(principal, SoCDeviceClaimTypes.DeviceId, out deviceId);

    public static bool TryGetInstallationSiteId(this ClaimsPrincipal? principal, out int installationSiteId) =>
        TryGetIntClaim(principal, SoCDeviceClaimTypes.InstallationSiteId, out installationSiteId);

    private static bool TryGetIntClaim(ClaimsPrincipal? principal, string claimType, out int value)
    {
        Claim? claim = principal?.FindFirst(claimType);
        if (claim is null ||
            !int.TryParse(claim.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
        {
            value = 0;
            return false;
        }

        return true;
    }
}
