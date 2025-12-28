using System.Runtime.Serialization;
using Microsoft.VisualStudio.Extensibility.UI;

namespace StringManipulation.VisualStudio.UI;

[DataContract]
public sealed class MarkdownTableDialogModel : NotifyPropertyChangedObject
{
    [DataMember]
    public string Delimiter
    {
        get;
        set => SetProperty(ref field, value);
    } = ",";
}
