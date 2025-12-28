using Microsoft.VisualStudio.Extensibility.UI;

namespace StringManipulation.VisualStudio.UI;

public sealed class HierarchicalSortDialog : RemoteUserControl
{
    private readonly HierarchicalSortDialogModel _model;

    public HierarchicalSortDialog()
        : this(new HierarchicalSortDialogModel())
    {
    }

    private HierarchicalSortDialog(HierarchicalSortDialogModel model)
        : base(dataContext: model)
    {
        _model = model;
    }

    public char Separator => string.IsNullOrEmpty(_model.Separator) ? '/' : _model.Separator[0];
}
