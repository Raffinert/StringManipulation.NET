using Microsoft.VisualStudio.Extensibility.UI;
using StyleType = StringManipulation.Core.Style;

namespace StringManipulation.VisualStudio.UI;

public sealed class SwitchCaseDialog : RemoteUserControl
{
    private readonly SwitchCaseDialogModel _model;

    public SwitchCaseDialog()
        : this(new SwitchCaseDialogModel())
    {
    }

    private SwitchCaseDialog(SwitchCaseDialogModel model)
        : base(model)
    {
        _model = model;
    }

    public StyleType SelectedStyle => _model.SelectedStyle;
}
