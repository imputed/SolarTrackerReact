namespace SolarTracker.SoCInterface.Application.HardwareTypes;

internal static class ApplicationTextCatalog
{
    internal static string HardwareTypesMissingFromBackendCatalog(IReadOnlyList<string> missingHardwareTypeKeys) =>
        $"The SoCInterface configuration references hardware type keys that do not exist in the Backend catalog: {string.Join(", ", missingHardwareTypeKeys)}.";
}
