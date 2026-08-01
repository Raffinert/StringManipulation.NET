using System.Runtime.Serialization;
using Microsoft.VisualStudio.Extensibility.UI;
using StringManipulation.Core;
using StyleType = StringManipulation.Core.Style;

namespace StringManipulation.VisualStudio.UI;

[DataContract]
public sealed class SwitchCaseDialogModel : NotifyPropertyChangedObject
{
    public SwitchCaseDialogModel(StyleType? selectedStyle = null)
    {
        Options = Enum.GetValues(typeof(StyleType))
            .Cast<StyleType>()
            .Where(s => s != StyleType.Unknown)
            .Select(style => new StyleOption(style, Example(style)))
            .OrderBy(o => o.Display)
            .ToList();

        SelectedOption = Options.FirstOrDefault(option => option.Value == selectedStyle)
                         ?? Options.FirstOrDefault();
    }

    [DataMember]
    public List<StyleOption> Options { get; set; }

    [DataMember]
    public StyleOption? SelectedOption
    {
        get;
        set => SetProperty(ref field, value);
    }

    public StyleType SelectedStyle => SelectedOption?.Value ?? StyleType.Unknown;

    private static string Example(StyleType style) => style.Transform(style.ToString());
}

[DataContract]
public sealed class StyleOption
{
    public StyleOption()
    {
    }

    public StyleOption(StyleType value, string display)
    {
        Value = value;
        Display = display;
    }

    [DataMember]
    public StyleType Value { get; set; }

    [DataMember]
    public string Display { get; set; } = string.Empty;
}
