using System.Collections.Concurrent;
using SolarTracker.Application.Authentication;

namespace SolarTracker.Infrastructure.Authentication;

public sealed class InMemorySoCDevicePairingStore : ISoCDevicePairingStore
{
    private readonly ConcurrentDictionary<string, SoCDevicePairing> byDeviceCode = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, string> userCodeToDeviceCode = new(StringComparer.Ordinal);

    public void Add(SoCDevicePairing pairing)
    {
        ArgumentNullException.ThrowIfNull(pairing);
        if (!byDeviceCode.TryAdd(pairing.DeviceCode, pairing))
            throw new InvalidOperationException(DuplicateDeviceCodeMessage);
        if (!userCodeToDeviceCode.TryAdd(pairing.UserCode, pairing.DeviceCode))
        {
            byDeviceCode.TryRemove(pairing.DeviceCode, out _);
            throw new InvalidOperationException(DuplicateUserCodeMessage);
        }
    }

    public SoCDevicePairing? FindByDeviceCode(string deviceCode)
    {
        ArgumentException.ThrowIfNullOrEmpty(deviceCode);
        return byDeviceCode.TryGetValue(deviceCode, out SoCDevicePairing? pairing) ? pairing : null;
    }

    public SoCDevicePairing? FindByUserCode(string userCode)
    {
        ArgumentException.ThrowIfNullOrEmpty(userCode);
        if (!userCodeToDeviceCode.TryGetValue(userCode, out string? deviceCode))
            return null;
        return byDeviceCode.TryGetValue(deviceCode, out SoCDevicePairing? pairing) ? pairing : null;
    }

    public IReadOnlyList<SoCDevicePairing> ListAll() => byDeviceCode.Values.ToArray();

    public bool ContainsUserCode(string userCode)
    {
        ArgumentException.ThrowIfNullOrEmpty(userCode);
        return userCodeToDeviceCode.ContainsKey(userCode);
    }

    public void Remove(string deviceCode)
    {
        ArgumentException.ThrowIfNullOrEmpty(deviceCode);
        if (byDeviceCode.TryRemove(deviceCode, out SoCDevicePairing? pairing))
            userCodeToDeviceCode.TryRemove(pairing.UserCode, out _);
    }

    public int RemoveExpired(DateTimeOffset now)
    {
        int removed = 0;
        foreach (KeyValuePair<string, SoCDevicePairing> entry in byDeviceCode)
        {
            if (!entry.Value.IsExpired(now))
                continue;
            if (byDeviceCode.TryRemove(entry.Key, out SoCDevicePairing? pairing))
            {
                userCodeToDeviceCode.TryRemove(pairing.UserCode, out _);
                removed++;
            }
        }
        return removed;
    }

    private const string DuplicateDeviceCodeMessage =
        "A SoC device pairing with the same device code already exists; aborting to keep the store consistent.";
    private const string DuplicateUserCodeMessage =
        "A SoC device pairing with the same user code already exists; aborting to keep the store consistent.";
}
