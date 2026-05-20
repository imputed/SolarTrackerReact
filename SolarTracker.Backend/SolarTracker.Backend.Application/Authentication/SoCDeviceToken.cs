using System.Security.Cryptography;
using System.Text;

namespace SolarTracker.Application.Authentication;

public static class SoCDeviceToken
{
    public const int RawByteLength = 32;

    public const int HashHexLength = 64;

    public const int PlaintextLength = 43;

    public static string Generate()
    {
        Span<byte> buffer = stackalloc byte[RawByteLength];
        RandomNumberGenerator.Fill(buffer);
        return Convert.ToBase64String(buffer)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }

    public static string Hash(string plaintextToken)
    {
        ArgumentNullException.ThrowIfNull(plaintextToken);

        int byteCount = Encoding.UTF8.GetByteCount(plaintextToken);
        if (byteCount <= 256)
        {
            Span<byte> bytes = stackalloc byte[byteCount];
            Encoding.UTF8.GetBytes(plaintextToken, bytes);
            return HashCore(bytes);
        }

        byte[] rented = System.Buffers.ArrayPool<byte>.Shared.Rent(byteCount);
        try
        {
            Span<byte> bytes = rented.AsSpan(0, byteCount);
            Encoding.UTF8.GetBytes(plaintextToken, bytes);
            return HashCore(bytes);
        }
        finally
        {
            System.Buffers.ArrayPool<byte>.Shared.Return(rented, clearArray: true);
        }
    }

    private static string HashCore(ReadOnlySpan<byte> bytes)
    {
        Span<byte> hash = stackalloc byte[SHA256.HashSizeInBytes];
        SHA256.HashData(bytes, hash);
        return Convert.ToHexString(hash);
    }
}
