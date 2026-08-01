using Microsoft.VisualStudio.Extensibility.UI;
using StringManipulation.Core;

namespace StringManipulation.VisualStudio.UI;

public sealed class RecentCommandsDialog : RemoteUserControl
{
    private readonly RecentCommandsDialogModel _model;

    public RecentCommandsDialog(IEnumerable<RecentCommand> commands)
        : this(new RecentCommandsDialogModel(commands))
    {
    }

    private RecentCommandsDialog(RecentCommandsDialogModel model)
        : base(dataContext: model)
    {
        _model = model;
    }

    public RecentCommand? SelectedCommand => _model.SelectedCommand;
}
