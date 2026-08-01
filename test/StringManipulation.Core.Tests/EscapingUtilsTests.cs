using System;
using Xunit;

namespace StringManipulation.Core.Tests;

public class EscapingUtilsTests
{
    [Fact]
    public void EscapeUnescape_CSharp()
    {
        const string input = "He said \"hi\"\nnew line";
        var escaped = EscapingUtils.EscapeCSharpRegular(input);
        const string expectedEscaped = """He said \"hi\"\nnew line""";
        Assert.Equal(expectedEscaped, escaped);
        var unescaped = EscapingUtils.UnescapeCStyle(escaped);
        Assert.Equal(input, unescaped);
    }

    [Fact]
    public void EscapeUnescape_Json()
    {
        const string input = "a\"b\nc";
        var escaped = EscapingUtils.EscapeJson(input);
        const string expectedEscaped = """a\"b\nc""";
        Assert.Equal(expectedEscaped, escaped);
        var unescaped = EscapingUtils.UnescapeJson(escaped);
        Assert.Equal(input, unescaped);
    }

    [Fact]
    public void EscapeUnescape_Html()
    {
        const string input = "<tag>&";
        var escaped = EscapingUtils.EscapeHtml(input);
        Assert.Equal("&lt;tag&gt;&amp;", escaped);
        var unescaped = EscapingUtils.UnescapeHtml(escaped);
        Assert.Equal(input, unescaped);
    }

    [Fact]
    public void EscapeCSharpRaw_UsesMinimumDelimiter()
    {
        const string input = "No \"escape\"";
        var escaped = EscapingUtils.EscapeCSharpRaw(input);
        var delimiter = new string('"', 3);
        Assert.Equal($"{delimiter}{input}{delimiter}", escaped);
    }

    [Fact]
    public void EscapeCSharpRaw_IncreasesDelimiterWhenNeeded()
    {
        const string input = "Contains \"\"\" quotes";
        var escaped = EscapingUtils.EscapeCSharpRaw(input);
        var delimiter = new string('"', 4);
        Assert.Equal($"{delimiter}{input}{delimiter}", escaped);
    }

    [Fact]
    public void EscapeCSharpRaw_MultiLine_UsesBlockFormat()
    {
        const string input = "first line\nsecond line";
        var escaped = EscapingUtils.EscapeCSharpRaw(input);
        var delimiter = new string('"', 3);
        Assert.Equal($"{delimiter}{Environment.NewLine}{input}{Environment.NewLine}{delimiter}", escaped);
    }

    [Fact]
    public void EscapeUnescape_CSharpInterpolated_RoundTripsEscapesAndBraces()
    {
        const string input = "C:\\temp\\{name}\nnext line";

        var escaped = EscapingUtils.EscapeCSharpInterpolated(input);

        Assert.Equal(input, EscapingUtils.UnescapeCSharpInterpolated(escaped));
    }

    [Fact]
    public void EscapeJson_EscapesAllControlCharacters()
    {
        const string input = "before\u0001after";

        var escaped = EscapingUtils.EscapeJson(input);

        Assert.DoesNotContain('\u0001', escaped);
        Assert.Equal(input, EscapingUtils.UnescapeJson(escaped));
    }
}
