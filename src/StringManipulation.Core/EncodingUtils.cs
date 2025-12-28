using System.Net;
using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Crypto.Digests;

namespace StringManipulation.Core;

public static class EncodingUtils
{
    public static string ToMd5Hex(string input) => ToHashHex(input, MD5.Create);
    public static string ToSha1Hex(string input) => ToHashHex(input, SHA1.Create);
    public static string ToSha256Hex(string input) => ToHashHex(input, SHA256.Create);
    public static string ToSha512Hex(string input) => ToHashHex(input, SHA512.Create);
    public static string ToSha3_256Hex(string input) => ToHashHex(input, new Sha3Digest(256));
    public static string ToSha3_512Hex(string input) => ToHashHex(input, new Sha3Digest(512));

    private static string ToHashHex(string input, Func<HashAlgorithm> factory)
    {
        var bytes = Encoding.UTF8.GetBytes(input);
        using var algo = factory();
        var hash = algo.ComputeHash(bytes);
        return ToHex(hash);
    }

    private static string ToHashHex(string input, Sha3Digest digest)
    {
        var bytes = Encoding.UTF8.GetBytes(input);
        digest.BlockUpdate(bytes, 0, bytes.Length);
        var output = new byte[digest.GetDigestSize()];
        digest.DoFinal(output, 0);
        return ToHex(output);
    }

    public static string ToHex(byte[] data)
    {
        var sb = new StringBuilder(data.Length * 2);
        foreach (var b in data)
            sb.Append(b.ToString("x2"));
        return sb.ToString();
    }

    public static byte[] FromHex(string hex)
    {
        if (hex.Length % 2 != 0) throw new ArgumentException("Hex string must have even length.", nameof(hex));
        var result = new byte[hex.Length / 2];
        for (int i = 0; i < result.Length; i++)
        {
            result[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
        }
        return result;
    }

    public static string Base64Encode(string input) => Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
    public static string Base64Decode(string input) => Encoding.UTF8.GetString(Convert.FromBase64String(input));

    public static string HexEncode(string input) => ToHex(Encoding.UTF8.GetBytes(input));
    public static string HexDecode(string input) => Encoding.UTF8.GetString(FromHex(input));

    public static string UrlEncode(string input) => WebUtility.UrlEncode(input);
    public static string UrlDecode(string input) => WebUtility.UrlDecode(input);

    public static long IsoToEpochMilliseconds(string iso)
    {
        var dto = DateTimeOffset.Parse(iso);
        return dto.ToUnixTimeMilliseconds();
    }

    public static string EpochMillisecondsToIso(long millis)
    {
        return DateTimeOffset.FromUnixTimeMilliseconds(millis).ToString("O");
    }
}
