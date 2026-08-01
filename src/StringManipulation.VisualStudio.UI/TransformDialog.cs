using Microsoft.VisualStudio.Extensibility.UI;
using StringManipulation.Core;

namespace StringManipulation.VisualStudio.UI;

public sealed class TransformDialog : RemoteUserControl
{
    private readonly TransformDialogModel _model;

    public TransformDialog(
        TransformOperation? selectedOperation = null,
        string? selectedMode = null,
        string? parameter = null)
        : this(new TransformDialogModel(selectedOperation, selectedMode, parameter))
    {
    }

    private TransformDialog(TransformDialogModel model)
        : base(dataContext: model)
    {
        _model = model;
    }

    public TransformOperation SelectedOperation => _model.SelectedOperation;
    public string SelectedMode => _model.SelectedMode ?? string.Empty;
    public string Parameter => _model.Parameter;
}
