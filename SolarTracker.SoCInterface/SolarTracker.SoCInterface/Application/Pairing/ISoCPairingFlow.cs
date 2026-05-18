namespace SolarTracker.SoCInterface.Application.Pairing;

internal interface ISoCPairingFlow
{
    Task RunAsync(CancellationToken cancellationToken);
}
