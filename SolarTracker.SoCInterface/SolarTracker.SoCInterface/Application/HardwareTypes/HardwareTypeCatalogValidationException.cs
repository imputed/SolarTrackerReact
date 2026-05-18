namespace SolarTracker.SoCInterface.Application.HardwareTypes;

public sealed class HardwareTypeCatalogValidationException : InvalidOperationException
{
    public HardwareTypeCatalogValidationException(IReadOnlyList<string> missingHardwareTypeKeys)
        : base(ApplicationTextCatalog.HardwareTypesMissingFromBackendCatalog(missingHardwareTypeKeys))
    {
        MissingHardwareTypeKeys = missingHardwareTypeKeys;
    }

    public IReadOnlyList<string> MissingHardwareTypeKeys { get; }
}
