using System.Text.Json;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace StringManipulation.Core;

public static class ConversionUtils
{
    private static readonly IDeserializer YamlDeserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .Build();

    private static readonly ISerializer YamlSerializer = new SerializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .JsonCompatible()
        .Build();

    public static string JsonToYaml(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var obj = FromJsonElement(doc.RootElement);
        var normalized = Normalize(obj);
        return YamlSerializer.Serialize(normalized);
    }

    private static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        WriteIndented = true
    };

    public static string YamlToJson(string yaml)
    {
        var obj = YamlDeserializer.Deserialize<object>(yaml);
        var normalized = Normalize(obj);
        return JsonSerializer.Serialize(normalized, JsonSerializerOptions);
    }

    private static object? Normalize(object? value)
    {
        switch (value)
        {
            case null:
                return null;
            case IDictionary<object, object> dict:
                var result = new Dictionary<string, object?>();
                foreach (var kvp in dict)
                {
                    result[kvp.Key.ToString() ?? string.Empty] = Normalize(kvp.Value);
                }
                return result;
            case IDictionary<string, object> stringDict:
                return stringDict.ToDictionary(k => k.Key, v => Normalize(v.Value));
            case IEnumerable<object?> list when value is not string:
                return list.Select(Normalize).ToList();
            case JsonElement element:
                return FromJsonElement(element);
            default:
                return value;
        }
    }

    private static object? FromJsonElement(JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                var dict = new Dictionary<string, object?>();
                foreach (var prop in element.EnumerateObject())
                {
                    dict[prop.Name] = FromJsonElement(prop.Value);
                }
                return dict;
            case JsonValueKind.Array:
                return element.EnumerateArray().Select(FromJsonElement).ToList();
            case JsonValueKind.String:
                return element.GetString();
            case JsonValueKind.Number:
                if (element.TryGetInt64(out var l)) return l;
                if (element.TryGetDouble(out var d)) return d;
                return element.GetRawText();
            case JsonValueKind.True:
                return true;
            case JsonValueKind.False:
                return false;
            case JsonValueKind.Null:
            case JsonValueKind.Undefined:
                return null;
            default:
                return element.GetRawText();
        }
    }
}
