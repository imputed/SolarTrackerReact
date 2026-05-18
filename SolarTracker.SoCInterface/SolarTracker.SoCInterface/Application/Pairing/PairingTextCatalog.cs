using System.Globalization;

namespace SolarTracker.SoCInterface.Application.Pairing;

internal static class PairingTextCatalog
{
    private const string BackendUnreachableTemplate =
        "Backend unreachable after {0} consecutive attempts.";

    internal static string BackendUnreachable(int attempts) =>
        string.Format(CultureInfo.InvariantCulture, BackendUnreachableTemplate, attempts);
}
