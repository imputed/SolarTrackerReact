namespace SolarTracker.SoCInterface.Application.HardwareTypes;

public interface IHardwareTypeCatalogValidator
{
    ValueTask ValidateAsync(CancellationToken cancellationToken);
}
