using Microsoft.VisualStudio.Extensibility.UI;

namespace StringManipulation.VisualStudio.UI;

public sealed class EncodeDecodeDialog : RemoteUserControl
{
    private readonly EncodeDecodeDialogModel _model;

    public EncodeDecodeDialog(string? selectedAction = null, string? selectedMode = null)
        : this(new EncodeDecodeDialogModel(selectedAction, selectedMode))
    {
    }

    private EncodeDecodeDialog(EncodeDecodeDialogModel model)
        : base(dataContext: model)
    {
        _model = model;
    }

    public string SelectedAction => _model.SelectedAction;
    public string SelectedMode => _model.SelectedMode;
}
