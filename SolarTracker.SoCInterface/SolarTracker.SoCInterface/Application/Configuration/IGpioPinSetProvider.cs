namespace SolarTracker.SoCInterface.Application.Configuration;

internal interface IGpioPinSetProvider
{
    ConfiguredGpioPinSet GetRequired(Guid solarModuleGuid);

    IReadOnlyList<ConfiguredGpioPinSet> ListPinSets();
}
