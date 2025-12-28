namespace StringManipulation.Core;

public class ColumnAligner
{
    private readonly ColumnAlignerModel _model;
    private List<ColumnAlignerLine>? _originalLines;

    public ColumnAligner() : this(new ColumnAlignerModel())
    {
    }

    public ColumnAligner(ColumnAlignerModel model)
    {
        _model = model;
    }

    public ColumnAligner(string separator) : this(new ColumnAlignerModel(separator))
    {
    }

    public List<string> Align(List<string> lines)
    {
        if (_model.SequentialProcessing)
        {
            foreach (var separator in _model.Separators.Where(s => !string.IsNullOrEmpty(s)))
            {
                var columnLines = lines.Select(l => new ColumnAlignerLine(_model, l, false, separator)).ToList();
                lines = Process(columnLines);
            }
        }
        else
        {
            var separators = _model.Separators.ToArray();
            var columnLines = lines.Select(l => new ColumnAlignerLine(_model, l, false, separators)).ToList();
            lines = Process(columnLines);
        }
        return lines;
    }

    public string Align(string text)
    {
        var result = text;
        if (_model.SequentialProcessing)
        {
            foreach (var separator in _model.Separators.Where(s => !string.IsNullOrEmpty(s)))
            {
                result = Reformat(result, separator);
            }
        }
        else
        {
            result = Reformat(result, _model.Separators.ToArray());
        }
        return result;
    }

    private string Reformat(string text, params string[] separators)
    {
        var lines = ToLines(text, separators);
        var processed = Process(lines);
        return string.Join("\n", processed.Select(s => s.TrimEnd('\r', '\n')));
    }

    private List<ColumnAlignerLine> ToLines(string text, params string[] separators)
    {
        var lines = new List<ColumnAlignerLine>();
        var split = text.Split('\n');
        var endedWithNewline = text.EndsWith("\n", StringComparison.Ordinal);
        for (int i = 0; i < split.Length; i++)
        {
            var isLast = i == split.Length - 1;
            var endsWithNextLine = !isLast || endedWithNewline;
            lines.Add(new ColumnAlignerLine(_model, split[i], endsWithNextLine, separators));
        }
        return lines;
    }

    private List<string> Process(List<ColumnAlignerLine> lines)
    {
        _originalLines = lines;

        lines = Sort(lines);

        if (_model.SortOnly)
        {
            return lines.Select(l => l.GetOriginalString()).ToList();
        }

        if (_model.KeepLeadingIndent)
        {
            var leadingIndent = MinLeadingIndent(lines);
            if (!string.IsNullOrEmpty(leadingIndent))
            {
                foreach (var line in lines)
                {
                    line.Append(leadingIndent);
                }
            }
        }

        var initialSeparatorPosition = InitialSeparatorPosition(lines);
        foreach (var line in lines)
        {
            line.AppendInitialSpace(initialSeparatorPosition);
        }

        var process = true;
        var column = 1;
        while (process)
        {
            process = false;
            var aligner = NewAligner(column, _model, lines);

            foreach (var line in lines)
            {
                line.AppendText(aligner);
            }

            foreach (var line in lines) line.Next();

            if (_model.AlignBy == ColumnAlignerModel.Align.Separators)
            {
                var maxLength = GetMaxLength(lines);
                foreach (var line in lines) line.AppendSpace(maxLength);
            }

            foreach (var line in lines) line.AppendSpaceBeforeSeparator();

            foreach (var line in lines) line.AppendSeparator();
            foreach (var line in lines) line.Next();
            foreach (var line in lines) line.AppendSpaceAfterSeparator();

            var max = GetMaxLength(lines);
            foreach (var line in lines) line.AppendSpace(max);

            foreach (var line in lines)
            {
                process = process || line.HasToken();
            }
            column++;
        }

        return lines.Select(l => l.GetString()).ToList();
    }

    private static CellAligner? NewAligner(int column, ColumnAlignerModel model, List<ColumnAlignerLine> lines)
    {
        var alignColumn = model.AlignRightColumnIndexes != null &&
                          model.AlignRightColumnIndexes.Split(' ').Contains(column.ToString(), StringComparer.Ordinal);

        if (model.RightAlignNumbers || model.RightAlignAll || alignColumn)
        {
            return new CellAligner(model, lines, alignColumn);
        }
        return null;
    }

    private List<ColumnAlignerLine> Sort(List<ColumnAlignerLine> lines)
    {
        foreach (var columnIndex in _model.ValidColumnSortOrder())
        {
            lines = Sort(lines, columnIndex);
        }
        return lines;
    }

    private List<ColumnAlignerLine> Sort(List<ColumnAlignerLine> lines, int index)
    {
        if (index <= 0) throw new SortException($"Invalid sort column index: {index}");
        if (lines.Count <= 1) return lines;

        List<ColumnAlignerLine> linesToSort;
        ColumnAlignerLine? firstLine = null;
        if (_model.SkipFirstRow)
        {
            firstLine = lines[0];
            linesToSort = lines.Skip(1).ToList();
        }
        else
        {
            linesToSort = lines;
        }

        var comparator = _model.SortSettings.GetStringComparer();
        linesToSort.Sort((o1, o2) =>
        {
            var s1 = o1.GetToken(index - 1);
            var s2 = o2.GetToken(index - 1);
            return comparator.Compare(s1, s2);
        });

        if (firstLine != null)
        {
            var result = new List<ColumnAlignerLine> { firstLine };
            result.AddRange(linesToSort);
            return result;
        }

        return linesToSort;
    }

    private static int GetMaxLength(IEnumerable<ColumnAlignerLine> lines) =>
        lines.Aggregate(0, (max, line) => Math.Max(max, line.ResultLength()));

    private static string MinLeadingIndent(IEnumerable<ColumnAlignerLine> lines)
    {
        string? result = null;
        foreach (var line in lines)
        {
            var leading = line.LeadingIndent;
            if ((result == null || leading.Length < result.Length) && !string.IsNullOrWhiteSpace(line.GetOriginalString()))
            {
                result = leading;
            }
        }
        return result ?? string.Empty;
    }

    private static int InitialSeparatorPosition(IEnumerable<ColumnAlignerLine> lines)
    {
        var max = 0;
        foreach (var line in lines)
        {
            max = Math.Max(max, line.CurrentTokenLength());
        }
        return max;
    }

    public List<string> GetDebugValues(int lineNumber)
    {
        if (_originalLines == null) return new List<string>();
        lineNumber--;
        var n = 0;
        for (int j = 0; j < _originalLines.Count; j++)
        {
            var line = _originalLines[j];
            if (line.GetOriginalString().Length > 0)
            {
                if (lineNumber <= j - n)
                {
                    // simplified: return tokens with indexes
                    var tokens = new List<string>();
                    var current = 1;
                    for (int i = 0; i < 10; i++)
                    {
                        var token = line.GetToken(i);
                        if (string.IsNullOrEmpty(token)) break;
                        tokens.Add($"{current} = {token}");
                        current++;
                    }
                    return tokens;
                }
            }
            else
            {
                n++;
            }
        }
        return new List<string>();
    }
}
