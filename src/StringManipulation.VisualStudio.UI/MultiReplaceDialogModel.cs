using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using Microsoft.VisualStudio.Extensibility.UI;
using StringManipulation.Core;

namespace StringManipulation.VisualStudio.UI;

[DataContract]
public sealed class MultiReplaceDialogModel : NotifyPropertyChangedObject
{
    [DataMember]
    public ObservableCollection<ReplaceRule> Rules { get; } = new();

    [DataMember]
    public AsyncCommand AddRuleCommand { get; }

    [DataMember]
    public AsyncCommand RemoveLastRuleCommand { get; }

    public MultiReplaceDialogModel()
    {
        Rules.Add(new ReplaceRule());

        AddRuleCommand = new AsyncCommand((_, _) =>
        {
            Rules.Add(new ReplaceRule());
            return Task.CompletedTask;
        });

        RemoveLastRuleCommand = new AsyncCommand((_, _) =>
        {
            if (Rules.Count > 1)
            {
                Rules.RemoveAt(Rules.Count - 1);
            }
            return Task.CompletedTask;
        });
    }

    public MultiReplaceModel ToModel() => new()
    {
        Rules = Rules.ToList()
    };
}
