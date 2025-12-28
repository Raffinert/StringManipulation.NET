using System;
using Xunit;

namespace StringManipulation.Core.Tests;

public class AlignUtilsTests
{
    [Fact]
    public void AlignColumns_Works()
    {
        var input = """
a,1
longer,22
""";
        var output = AlignUtils.AlignColumns(input, ',');
        var expected = """
a      1
longer 22
""".ReplaceLineEndings(Environment.NewLine).TrimEnd();

        Assert.Equal(expected, output);
    }
}
