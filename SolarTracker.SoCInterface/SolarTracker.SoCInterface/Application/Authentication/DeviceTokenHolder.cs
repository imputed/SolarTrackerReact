namespace SolarTracker.SoCInterface.Application.Authentication;

public sealed class DeviceTokenHolder
{
    private string? current;
    private readonly Lock gate = new();

    public string? Current
    {
        get
        {
            lock (gate)
                return current;
        }
    }

    public void Set(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        lock (gate)
            current = token;
    }

    public void Clear()
    {
        lock (gate)
            current = null;
    }
}
