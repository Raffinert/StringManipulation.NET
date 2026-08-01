using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace StringManipulation.Core;

public enum RecentCommandKind
{
    SwitchCase,
    EncodeDecode,
    QuickTransform
}

/// <summary>
/// A serializable preset for a text transformation. It deliberately contains only
/// command configuration; it never stores selected editor text.
/// </summary>
[DataContract]
public sealed class RecentCommand
{
    [DataMember]
    public RecentCommandKind Kind { get; set; }

    [DataMember]
    public string Primary { get; set; } = string.Empty;

    [DataMember]
    public string Mode { get; set; } = string.Empty;

    [DataMember]
    public string Parameter { get; set; } = string.Empty;

    [DataMember]
    [JsonIgnore]
    public string Display => Kind switch
    {
        RecentCommandKind.SwitchCase => $"Switch case: {Primary}",
        RecentCommandKind.EncodeDecode => $"{Primary}: {Mode}",
        RecentCommandKind.QuickTransform => $"Manipulation: {Primary} → {Mode}",
        _ => Primary
    };

    public bool HasSameConfigurationAs(RecentCommand other) =>
        Kind == other.Kind &&
        string.Equals(Primary, other.Primary, StringComparison.Ordinal) &&
        string.Equals(Mode, other.Mode, StringComparison.Ordinal) &&
        string.Equals(Parameter, other.Parameter, StringComparison.Ordinal);
}
