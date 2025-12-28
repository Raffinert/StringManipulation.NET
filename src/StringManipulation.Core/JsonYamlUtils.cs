using System.Text.Json;

namespace StringManipulation.Core;

public static class JsonYamlUtils
{
    public static string MinifyJson(string input)
    {
        using var doc = JsonDocument.Parse(input);
        return JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = false });
    }

    public static string PrettyJson(string input)
    {
        using var doc = JsonDocument.Parse(input);
        return JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = true });
    }

    public static string MinifyYaml(string input) => ConversionUtils.YamlToJson(input);
    public static string PrettyYaml(string input)
    {
        var json = ConversionUtils.YamlToJson(input);
        return JsonToPrettyYaml(json);
    }

    private static string JsonToPrettyYaml(string json)
    {
        var yaml = ConversionUtils.JsonToYaml(json);
        return yaml;
    }
}
