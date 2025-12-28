using Xunit;

namespace StringManipulation.Core.Tests;

public class StyleTests
{
    [Theory]
    [InlineData("foo_bar", Style.CamelCase, "fooBar")]
    [InlineData("FooBar", Style.SnakeCase, "foo_bar")]
    [InlineData("HTTPServer", Style.SnakeCase, "http_server")]
    [InlineData("fooBar", Style.KebabLowercase, "foo-bar")]
    [InlineData("foo-bar", Style.PascalCase, "FooBar")]
    public void SwitchCase_Works(string input, Style target, string expected)
    {
        var actual = target.Transform(input);
        Assert.Equal(expected, actual);
    }
}
