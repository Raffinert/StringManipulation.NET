namespace StringManipulation.Core;

internal sealed class CellAligner
{
    private readonly ColumnAlignerModel _model;
    private readonly bool _alignColumn;
    private int _maxTokenLength;

    public CellAligner(ColumnAlignerModel model, List<ColumnAlignerLine> lines, bool alignColumn)
    {
        _alignColumn = alignColumn;
        _model = model;

        AlignDecimalPlaces(lines);
        foreach (var line in lines)
        {
            _maxTokenLength = System.Math.Max(_maxTokenLength, line.CurrentTokenLength());
        }
    }

    private void AlignDecimalPlaces(IEnumerable<ColumnAlignerLine> lines)
    {
        var separator = _model.DecimalPlaceSeparator;
        if (!_model.AlignDecimalSeparator || string.IsNullOrEmpty(separator))
        {
            return;
        }

        var maxDecimalLength = 0;
        foreach (var line in lines)
        {
            if (!line.HasToken()) continue;
            var token = line.GetToken(0) ?? string.Empty;
            if (StringUtil.IsNumber(token))
            {
                maxDecimalLength = System.Math.Max(maxDecimalLength, DecimalLength(token, separator));
            }
        }

        if (maxDecimalLength == 0) return;

        foreach (var line in lines)
        {
            if (!line.HasToken()) continue;
            var token = line.GetToken(0) ?? string.Empty;
            if (StringUtil.IsNumber(token))
            {
                var decLength = DecimalLength(token, separator);
                if (decLength < maxDecimalLength)
                {
                    var pad = maxDecimalLength - decLength;
                    line.SetCurrentToken(token.PadRight(token.Length + pad));
                }
            }
        }
    }

    private static int DecimalLength(string token, string separator)
    {
        var i = token.LastIndexOf(separator, System.StringComparison.Ordinal);
        return i == -1 ? 0 : token.Length - i;
    }

    public string Align(string str)
    {
        if (string.IsNullOrEmpty(str)) return str;

        if (_model.RightAlignAll || _alignColumn)
        {
            return StringUtil.RightAlign(str, _maxTokenLength);
        }

        if (_model.RightAlignNumbers && StringUtil.IsNumber(str))
        {
            return StringUtil.RightAlign(str, _maxTokenLength);
        }

        return str;
    }
}
