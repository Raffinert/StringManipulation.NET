using System.Runtime.Serialization;
using Microsoft.VisualStudio.Extensibility.UI;

namespace StringManipulation.VisualStudio.UI;

[DataContract]
public sealed class ColumnAlignDialogModel : NotifyPropertyChangedObject
{
    [DataMember]
    public string Separators
    {
        get;
        set => SetProperty(ref field, value);
    } = ",";

    [DataMember]
    public bool SpaceBeforeSeparator
    {
        get;
        set => SetProperty(ref field, value);
    } = true;

    [DataMember]
    public bool SpaceAfterSeparator
    {
        get;
        set => SetProperty(ref field, value);
    } = true;

    [DataMember]
    public bool TrimValues
    {
        get;
        set => SetProperty(ref field, value);
    } = true;

    [DataMember]
    public bool RightAlignNumbers
    {
        get;
        set => SetProperty(ref field, value);
    } = false;

    [DataMember]
    public bool AlignDecimalSeparator
    {
        get;
        set => SetProperty(ref field, value);
    }

    [DataMember]
    public string DecimalSeparator
    {
        get;
        set => SetProperty(ref field, value);
    } = ".";

    [DataMember]
    public string SortColumn
    {
        get;
        set => SetProperty(ref field, value);
    } = string.Empty;

    [DataMember]
    public bool SortDescending
    {
        get;
        set => SetProperty(ref field, value);
    }

    [DataMember]
    public bool SkipFirstRow
    {
        get;
        set => SetProperty(ref field, value);
    }
}
