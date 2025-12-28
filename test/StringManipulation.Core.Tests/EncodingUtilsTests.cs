using Xunit;

namespace StringManipulation.Core.Tests;

public class EncodingUtilsTests
{
    [Fact]
    public void Base64_Roundtrip()
    {
        const string input = "hello world";
        var encoded = EncodingUtils.Base64Encode(input);
        var decoded = EncodingUtils.Base64Decode(encoded);
        Assert.Equal(input, decoded);
    }

    [Fact]
    public void Hex_Roundtrip()
    {
        const string input = "Hello!";
        var encoded = EncodingUtils.HexEncode(input);
        var decoded = EncodingUtils.HexDecode(encoded);
        Assert.Equal(input, decoded);
    }

    [Fact]
    public void UrlEncodeDecode_Roundtrip()
    {
        const string input = """A B&C=1+2""";
        var encoded = EncodingUtils.UrlEncode(input);
        var decoded = EncodingUtils.UrlDecode(encoded);
        Assert.Equal(input, decoded);
    }

    [Fact]
    public void Hashing_ProducesExpectedLengths()
    {
        const string input = "abc";
        Assert.Equal(32, EncodingUtils.ToMd5Hex(input).Length);
        Assert.Equal(40, EncodingUtils.ToSha1Hex(input).Length);
        Assert.Equal(64, EncodingUtils.ToSha256Hex(input).Length);
        Assert.Equal(128, EncodingUtils.ToSha512Hex(input).Length);
    }

    [Fact]
    public void Timestamp_Conversions()
    {
        const string iso = """2024-01-02T03:04:05.006Z""";
        var millis = EncodingUtils.IsoToEpochMilliseconds(iso);
        var back = EncodingUtils.EpochMillisecondsToIso(millis);
        const string expected = """2024-01-02T03:04:05.0060000+00:00""";
        Assert.Equal(expected, back);
    }
}
