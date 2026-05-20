using System.Security.Cryptography;
using System.Text;
using SolarTracker.Application.Authentication;

namespace SolarTracker.Tests.UnitTests.Application.Authentication;

public sealed class SoCDeviceTokenUnitTests
{
    [Fact]
    public void Generate_ShouldReturnUrlSafeBase64TokenOfFortyThreeCharacters()
    {
        string token = SoCDeviceToken.Generate();

        Assert.Equal(43, token.Length);
        Assert.DoesNotContain('+', token);
        Assert.DoesNotContain('/', token);
        Assert.DoesNotContain('=', token);
        Assert.All(token, c =>
            Assert.True(
                char.IsLetterOrDigit(c) || c == '-' || c == '_',
                $"Unexpected character '{c}' in token."));
    }

    [Fact]
    public void Generate_ShouldProduceDistinctTokensAcrossInvocations()
    {
        HashSet<string> tokens = [];

        for (int i = 0; i < 32; i++)
            Assert.True(tokens.Add(SoCDeviceToken.Generate()));
    }

    [Fact]
    public void Hash_ShouldReturnSha256HexHashOfUtf8EncodedToken()
    {
        const string Plaintext = "example-token-value";
        string expected = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Plaintext)));

        string actual = SoCDeviceToken.Hash(Plaintext);

        Assert.Equal(SoCDeviceToken.HashHexLength, actual.Length);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Hash_ShouldReturnSameValueForSameToken()
    {
        string token = SoCDeviceToken.Generate();

        string first = SoCDeviceToken.Hash(token);
        string second = SoCDeviceToken.Hash(token);

        Assert.Equal(first, second);
    }

    [Fact]
    public void Hash_ShouldHandleLargeInputsWithoutCorruption()
    {
        string longPlaintext = new('a', 1024);
        string expected = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(longPlaintext)));

        string actual = SoCDeviceToken.Hash(longPlaintext);

        Assert.Equal(expected, actual);
    }
}
