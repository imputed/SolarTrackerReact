namespace SolarTracker.SoCInterface.Application.Pairing;

public sealed class BackendUnreachableException(int attempts)
    : Exception(PairingTextCatalog.BackendUnreachable(attempts))
{
    public int Attempts { get; } = attempts;
}
