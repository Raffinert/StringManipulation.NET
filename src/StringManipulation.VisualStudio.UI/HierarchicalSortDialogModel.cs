using System.Runtime.Serialization;
using Microsoft.VisualStudio.Extensibility.UI;

namespace StringManipulation.VisualStudio.UI;

[DataContract]
public sealed class HierarchicalSortDialogModel : NotifyPropertyChangedObject
{
    [DataMember]
    public string Separator
    {
        get;
        set => SetProperty(ref field, value);
    } = "/";
}
