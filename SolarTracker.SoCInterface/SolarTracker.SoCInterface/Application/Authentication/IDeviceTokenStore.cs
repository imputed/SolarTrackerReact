namespace SolarTracker.SoCInterface.Application.Authentication;

public interface IDeviceTokenStore
{
    ValueTask<string?> TryLoadAsync(CancellationToken cancellationToken);

    ValueTask SaveAsync(string token, CancellationToken cancellationToken);
}
