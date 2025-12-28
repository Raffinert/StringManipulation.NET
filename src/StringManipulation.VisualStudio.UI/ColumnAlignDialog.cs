using Microsoft.VisualStudio.Extensibility.UI;
using StringManipulation.Core;

namespace StringManipulation.VisualStudio.UI;

public sealed class ColumnAlignDialog : RemoteUserControl
{
    private readonly ColumnAlignDialogModel _model;

    public ColumnAlignDialog()
        : this(new ColumnAlignDialogModel())
    {
    }

    private ColumnAlignDialog(ColumnAlignDialogModel model)
        : base(model)
    {
        _model = model;
    }

    public ColumnAlignerModel BuildModel()
    {
        var separators = (_model.Separators ?? string.Empty)
            .Split([' '], StringSplitOptions.RemoveEmptyEntries)
            .ToList();
        if (separators.Count == 0)
        {
            separators.Add(",");
        }

        var model = new ColumnAlignerModel(separators.ToArray())
        {
            SpaceBeforeSeparator = _model.SpaceBeforeSeparator,
            SpaceAfterSeparator = _model.SpaceAfterSeparator,
            TrimValues = _model.TrimValues,
            RightAlignNumbers = _model.RightAlignNumbers,
            AlignDecimalSeparator = _model.AlignDecimalSeparator,
            DecimalPlaceSeparator = _model.DecimalSeparator ?? ".",
            SkipFirstRow = _model.SkipFirstRow,
            SortSettings = new SortSettings { Descending = _model.SortDescending },
            AlignBy = ColumnAlignerModel.Align.Separators
        };

        if (!string.IsNullOrWhiteSpace(_model.SortColumn) && int.TryParse(_model.SortColumn, out var column) && column > 0)
        {
            model.ColumnSortOrder = column.ToString();
        }

        return model;
    }
}
