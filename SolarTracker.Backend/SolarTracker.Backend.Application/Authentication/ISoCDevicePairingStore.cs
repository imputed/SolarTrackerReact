namespace SolarTracker.Application.Authentication;

public interface ISoCDevicePairingStore
{
    void Add(SoCDevicePairing pairing);

    SoCDevicePairing? FindByDeviceCode(string deviceCode);

    SoCDevicePairing? FindByUserCode(string userCode);

    IReadOnlyList<SoCDevicePairing> ListAll();

    bool ContainsUserCode(string userCode);

    void Remove(string deviceCode);

    int RemoveExpired(DateTimeOffset now);
}
