using System.Security.Cryptography;

namespace SolarTracker.Application.Authentication;

public static class SoCPairingUserCode
{
    public const int Length = 8;

    private const string Alphabet = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";

    public static string Generate()
    {
        Span<byte> bytes = stackalloc byte[Length];
        RandomNumberGenerator.Fill(bytes);

        Span<char> chars = stackalloc char[Length];
        for (int i = 0; i < Length; i++)
            chars[i] = Alphabet[bytes[i] % Alphabet.Length];

        return new string(chars);
    }

    public static string Format(string userCode)
    {
        ArgumentNullException.ThrowIfNull(userCode);
        if (userCode.Length != Length)
            return userCode;

        return string.Concat(userCode.AsSpan(0, 4), "-", userCode.AsSpan(4, 4));
    }
}
