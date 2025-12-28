using Microsoft.VisualStudio.Extensibility.UI;
using StringManipulation.Core;

namespace StringManipulation.VisualStudio.UI;

public sealed class MultiReplaceDialog : RemoteUserControl
{
    private readonly MultiReplaceDialogModel _model;

    public MultiReplaceDialog()
        : this(new MultiReplaceDialogModel())
    {
    }

    private MultiReplaceDialog(MultiReplaceDialogModel model)
        : base(dataContext: model)
    {
        _model = model;
    }

    public MultiReplaceModel Model => _model.ToModel();
}
