using Microsoft.VisualStudio.Extensibility.UI;

namespace StringManipulation.VisualStudio.UI;

public sealed class MarkdownTableDialog : RemoteUserControl
{
    private readonly MarkdownTableDialogModel _model;

    public MarkdownTableDialog()
        : this(new MarkdownTableDialogModel())
    {
    }

    private MarkdownTableDialog(MarkdownTableDialogModel model)
        : base(dataContext: model)
    {
        _model = model;
    }

    public char Delimiter => string.IsNullOrEmpty(_model.Delimiter) ? ',' : _model.Delimiter[0];
}
