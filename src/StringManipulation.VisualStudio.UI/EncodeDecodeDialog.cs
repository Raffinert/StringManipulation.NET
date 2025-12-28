using Microsoft.VisualStudio.Extensibility.UI;

namespace StringManipulation.VisualStudio.UI;

public sealed class EncodeDecodeDialog : RemoteUserControl
{
    private readonly EncodeDecodeDialogModel _model;

    public EncodeDecodeDialog()
        : this(new EncodeDecodeDialogModel())
    {
    }

    private EncodeDecodeDialog(EncodeDecodeDialogModel model)
        : base(model)
    {
        _model = model;
    }

    public string SelectedAction => _model.SelectedAction;
    public string SelectedMode => _model.SelectedMode;
}
