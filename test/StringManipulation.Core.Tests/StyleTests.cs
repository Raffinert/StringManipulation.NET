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

    [Theory]
    [InlineData("user_account_id\r\norder_created_at\r\nmax_retry_count", Style.CamelCase, "userAccountId\r\norderCreatedAt\r\nmaxRetryCount")]
    [InlineData("user_account_id\norder_created_at\n", Style.CamelCase, "userAccountId\norderCreatedAt\n")]
    [InlineData("fooBar\r\n\r\nbazQux", Style.SnakeCase, "foo_bar\r\n\r\nbaz_qux")]
    [InlineData("    fooBar,\r\n    bazQux ", Style.KebabLowercase, "    foo-bar,\r\n    baz-qux ")]
    [InlineData("foo bar\rbaz qux", Style.PascalCase, "FooBar\rBazQux")]
    public void SwitchCase_ConvertsEachLineSeparately(string input, Style target, string expected)
    {
        var actual = target.Transform(input);
        Assert.Equal(expected, actual);
    }
}
