namespace SolarTracker.SoCInterface.Application.Pairing;

public sealed class BackendUnreachableException(int attempts)
    : Exception($"Backend unreachable after {attempts} consecutive attempts.")
{
    public int Attempts { get; } = attempts;
}
