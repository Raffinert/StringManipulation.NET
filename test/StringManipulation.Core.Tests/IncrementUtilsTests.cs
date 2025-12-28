using Xunit;

namespace StringManipulation.Core.Tests;

public class IncrementUtilsTests
{
    [Fact]
    public void IncrementNumbers_Works()
    {
        var result = IncrementUtils.IncrementNumbers("a1 b2", 1);
        Assert.Equal("a2 b3", result);
    }
}
