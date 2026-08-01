using System.Text.Json;
using System.Text.RegularExpressions;

namespace StringManipulation.Core;

[System.Runtime.Serialization.DataContract]
public class ReplaceRule
{
    [System.Runtime.Serialization.DataMember]
    public string Search { get; set; } = string.Empty;

    [System.Runtime.Serialization.DataMember]
    public string Replace { get; set; } = string.Empty;

    [System.Runtime.Serialization.DataMember]
    public bool UseRegex { get; set; }
}

[System.Runtime.Serialization.DataContract]
public class MultiReplaceModel
{
    [System.Runtime.Serialization.DataMember]
    public List<ReplaceRule> Rules { get; set; } = new();
}

public static class MultiReplace
{
    public static string Apply(string input, MultiReplaceModel model)
    {
        var result = input;
        foreach (var rule in model.Rules)
        {
            if (rule.UseRegex)
            {
                result = Regex.Replace(result, rule.Search, rule.Replace);
            }
            else
            {
                result = result.Replace(rule.Search, rule.Replace);
            }
        }
        return result;
    }

    public static MultiReplaceModel Load(string path)
    {
        if (!File.Exists(path)) return new MultiReplaceModel();
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<MultiReplaceModel>(json) ?? new MultiReplaceModel();
    }

    public static void Save(string path, MultiReplaceModel model)
    {
        var json = JsonSerializer.Serialize(model, new JsonSerializerOptions { WriteIndented = true });
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
        File.WriteAllText(path, json);
    }
}
