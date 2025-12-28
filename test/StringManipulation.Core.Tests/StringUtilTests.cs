using Xunit;

namespace StringManipulation.Core.Tests;

public class StringUtilTests
{
    [Fact]
    public void NonAscii_ToUnicode()
    {
        const string input = "\u017e\u016f\u0148";
        var result = StringUtil.NonAsciiToUnicode(input);
        const string expected = """\u017e\u016f\u0148""";
        Assert.Equal(expected, result);
    }

    [Fact]
    public void EscapedUnicode_ToPlainString()
    {
        const string input = """\u017e\u016f\u0148""";
        var result = StringUtil.EscapedUnicodeToString(input);
        const string expected = "\u017e\u016f\u0148";
        Assert.Equal(expected, result);
    }
}
