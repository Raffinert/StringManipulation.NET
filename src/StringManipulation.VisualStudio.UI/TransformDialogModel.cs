using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using Microsoft.VisualStudio.Extensibility.UI;
using StringManipulation.Core;

namespace StringManipulation.VisualStudio.UI;

[DataContract]
public sealed class TransformDialogModel : NotifyPropertyChangedObject
{
    public TransformDialogModel(
        TransformOperation? selectedOperation = null,
        string? selectedMode = null,
        string? parameter = null)
    {
        Operations = new ObservableCollection<TransformOperation>((TransformOperation[])Enum.GetValues(typeof(TransformOperation)));
        Modes = new ObservableCollection<string>();
        SelectedOperation = selectedOperation is { } operation && Operations.Contains(operation)
            ? operation
            : TransformOperation.Escape;

        if (Modes.Contains(selectedMode ?? string.Empty))
        {
            SelectedMode = selectedMode;
        }

        if (parameter is not null)
        {
            Parameter = parameter;
        }
    }

    [DataMember]
    public ObservableCollection<TransformOperation> Operations { get; }

    [DataMember]
    public ObservableCollection<string> Modes
    {
        get;
        private set => SetProperty(ref field, value);
    }

    [DataMember]
    public TransformOperation SelectedOperation
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                UpdateModes();
            }
        }
    } = (TransformOperation)(-1);

    [DataMember]
    public string? SelectedMode
    {
        get;
        set => SetProperty(ref field, value);
    }

    [DataMember]
    public string Parameter
    {
        get;
        set => SetProperty(ref field, value);
    } = string.Empty;

    private void UpdateModes()
    {
        var modes = new ObservableCollection<string>(GetModesForOperation(SelectedOperation));
        Modes = modes;
        SelectedMode = Modes.Count > 0 ? Modes[0] : null;
        UpdateParameterDefault();
    }

    private void UpdateParameterDefault()
    {
        Parameter = SelectedOperation switch
        {
            TransformOperation.Increment => "1",
            TransformOperation.Align => "\\t",
            _ => string.Empty
        };
    }

    private static IEnumerable<string> GetModesForOperation(TransformOperation op) => op switch
    {
        TransformOperation.Escape => new[] { "java", "js", "csharp", "csharp-verbatim", "csharp-interpolated", "csharp-raw", "json", "html", "xml", "php", "sql" },
        TransformOperation.Unescape => new[] { "java", "js", "csharp", "csharp-verbatim", "csharp-interpolated", "json", "html", "xml", "php" },
        TransformOperation.Sort => new[] { "asc", "desc", "length-asc", "length-desc", "reverse", "shuffle", "hierarchical" },
        TransformOperation.Filter => new[] { "trim", "trim-leading", "trim-trailing", "trim-all-spaces", "collapse-ws", "remove-empty", "remove-empty-consecutive", "dedupe", "dupes-only", "grep", "invert-grep", "remove-all-spaces", "camel-to-text" },
        TransformOperation.Increment => new[] { "delta" },
        TransformOperation.Quote => new[] { "swap-double-single", "swap-double-backtick", "swap-single-backtick", "shift" },
        TransformOperation.PathSeparators => new[] { "win", "unix", "swap" },
        TransformOperation.Convert => new[] { "json-to-yaml", "yaml-to-json" },
        TransformOperation.Json => new[] { "pretty", "minify" },
        TransformOperation.Yaml => new[] { "pretty", "minify" },
        TransformOperation.Align => new[] { "delimiter" },
        _ => Array.Empty<string>()
    };
}
