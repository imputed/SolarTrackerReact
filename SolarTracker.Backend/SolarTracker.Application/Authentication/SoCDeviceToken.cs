using System.Security.Cryptography;
using System.Text;

namespace SolarTracker.Application.Authentication;

/// <summary>
/// Utilities for creating and hashing SoC device authentication tokens.
/// Tokens carry 256 bits of entropy, are returned to the operator exactly
/// once in plaintext and persisted only as their SHA-256 hex hash.
/// </summary>
public static class SoCDeviceToken
{
    public const int RawByteLength = 32;

    public const int HashHexLength = 64;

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
