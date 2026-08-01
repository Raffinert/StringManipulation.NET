using System.Runtime.Serialization;
using Microsoft.VisualStudio.Extensibility.UI;

namespace StringManipulation.VisualStudio.UI;

[DataContract]
public sealed class EncodeDecodeDialogModel : NotifyPropertyChangedObject
{
    private static readonly List<string> EncodeModes = ["md5", "sha1", "sha256", "sha512", "base64", "hex", "url", "unicode"];
    private static readonly List<string> DecodeModes = ["base64", "hex", "url", "unicode"];
    private static readonly List<string> TimestampModes = ["iso-to-epoch", "epoch-to-iso"];

    public EncodeDecodeDialogModel(string? selectedAction = null, string? selectedMode = null)
    {
        Actions = ["encode", "decode", "timestamp"];
        SelectedAction = Actions.Contains(selectedAction ?? string.Empty) ? selectedAction! : Actions[0];
        if (Modes.Contains(selectedMode ?? string.Empty))
        {
            SelectedMode = selectedMode!;
        }
    }

    [DataMember]
    public List<string> Actions { get; set; }

    [DataMember]
    public string SelectedAction
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                Modes = value switch
                {
                    "encode" => EncodeModes,
                    "decode" => DecodeModes,
                    "timestamp" => TimestampModes,
                    _ => []
                };
                SelectedMode = Modes.Count > 0 ? Modes[0] : string.Empty;
            }
        }
    } = string.Empty;

    [DataMember]
    public List<string> Modes
    {
        get;
        set => SetProperty(ref field, value);
    } = [];

    [DataMember]
    public string SelectedMode
    {
        get;
        set => SetProperty(ref field, value);
    } = string.Empty;
}
