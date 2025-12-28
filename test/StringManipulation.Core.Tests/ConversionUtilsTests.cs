using System;
using Xunit;

namespace StringManipulation.Core.Tests;

public class ConversionUtilsTests
{
    [Fact]
    public void JsonToYamlAndBack_Roundtrip()
    {
        var json = """{"foo":"bar","nums":[1,2]}""";
        var yaml = ConversionUtils.JsonToYaml(json);
        var expectedYaml = """{"foo": "bar", "nums": [1, 2]}""" + Environment.NewLine;
        Assert.Equal(expectedYaml, yaml);

        var back = ConversionUtils.YamlToJson(yaml);
        var expectedJson = """
{
  "foo": "bar",
  "nums": [
    "1",
    "2"
  ]
}
""".ReplaceLineEndings(Environment.NewLine);
        Assert.Equal(expectedJson, back);
    }
}
