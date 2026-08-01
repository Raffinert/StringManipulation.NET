using System.Runtime.Serialization;
using Microsoft.VisualStudio.Extensibility.UI;
using StringManipulation.Core;

namespace StringManipulation.VisualStudio.UI;

[DataContract]
public sealed class RecentCommandsDialogModel : NotifyPropertyChangedObject
{
    public RecentCommandsDialogModel(IEnumerable<RecentCommand> commands)
    {
        Commands = commands.ToList();
        SelectedCommand = Commands.FirstOrDefault();
    }

    [DataMember]
    public List<RecentCommand> Commands { get; }

    [DataMember]
    public RecentCommand? SelectedCommand
    {
        get;
        set => SetProperty(ref field, value);
    }
}
