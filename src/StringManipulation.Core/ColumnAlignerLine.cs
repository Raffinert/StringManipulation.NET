using System.Text.RegularExpressions;

namespace StringManipulation.Core;

internal class ColumnAlignerLine
{
    private readonly string[] _split;
    private readonly ColumnAlignerModel _model;
    private readonly string _originalText;
    private readonly HashSet<string> _separators;
    private int _index;

    public string LeadingIndent { get; }
    public bool EndsWithNextLine { get; }

    private readonly System.Text.StringBuilder _sb = new();
    private readonly bool _hasSeparatorBeforeFirstToken;

    public ColumnAlignerLine(ColumnAlignerModel model, string textPart, bool endsWithNextLine, params string[] separator)
    {
        _model = model;
        _originalText = textPart;
        EndsWithNextLine = endsWithNextLine;
        _separators = new HashSet<string>(separator ?? Array.Empty<string>());

        LeadingIndent = Leading(textPart);
        if (_model.TrimLines)
        {
            textPart = textPart.Trim();
        }

        _split = FixedStringTokenScanner.SplitToFixedStringTokensAndOtherTokens(textPart, _model.MaxSeparatorsPerLineAsInt(), separator ?? Array.Empty<string>())
            .ToArray();

        if (_model.TrimValues)
        {
            for (int i = 0; i < _split.Length; i++)
            {
                if (!IsSeparator(_split[i]))
                {
                    _split[i] = _split[i].Trim();
                }
            }
        }

        _hasSeparatorBeforeFirstToken = _split.Length > 0 && _split[0].Length == 0;
    }

    public static string Leading(ReadOnlySpan<char> input)
    {
        int idx = 0;
        while (idx < input.Length && char.IsWhiteSpace(input[idx])) idx++;
        return new string(input.Slice(0, idx).ToArray());
    }

    public void AppendInitialSpace(int initialSeparatorPosition)
    {
        if (HasToken() && _hasSeparatorBeforeFirstToken)
        {
            var initialSpaces = initialSeparatorPosition - 1;
            for (int j = 0; j < initialSpaces; j++)
            {
                _sb.Append(' ');
            }
        }
    }

    public void AppendText(CellAligner? cellAligner)
    {
        if (HasToken())
        {
            var str = CurrentToken();
            if (cellAligner != null)
            {
                str = cellAligner.Align(str);
            }
            _sb.Append(str);
        }
    }

    private string CurrentToken() => _split[_index];
    public void SetCurrentToken(string token) => _split[_index] = token;

    public void AppendSpace(int maxLength)
    {
        if (HasToken())
        {
            var appendSpaces = Math.Max(0, maxLength - GetSbLength());
            for (int j = 0; j < appendSpaces; j++)
            {
                _sb.Append(' ');
            }
        }
    }

    private int GetSbLength()
    {
        if (_model.SbcCaseWorkaround)
        {
            var s = _sb.ToString();
            return Regex.Replace(s, "[^ \\x00-\\xff]", "xx").Length;
        }
        return _sb.Length;
    }

    public void AppendSpaceBeforeSeparator()
    {
        if (_model.SpaceBeforeSeparator && HasToken() && IsSeparator(_split[_index]) && _split[_index] != " " && _sb.Length > 0)
        {
            _sb.Append(' ');
        }
    }

    public void AppendSpaceAfterSeparator()
    {
        if (HasToken())
        {
            if (_model.SpaceAfterSeparator && !string.Equals(_split[_index - 1], " ", StringComparison.Ordinal) && HasNotEmptyToken() && !TokenStartsWithSpace())
            {
                _sb.Append(' ');
            }
        }
    }

    public void AppendSeparator()
    {
        if (HasToken())
        {
            var str = _split[_index];
            if (IsSeparator(str))
            {
                _sb.Append(str);
            }
            else
            {
                _index--; // backtrack
            }
        }
    }

    private bool IsSeparator(string str) => _separators.Contains(str);

    private bool TokenStartsWithSpace() => !_model.TrimValues && _split[_index].StartsWith(" ");

    public int ResultLength() => GetSbLength();
    public bool HasToken() => _index < _split.Length;
    public bool HasNextToken() => HasToken() && _index + 1 < _split.Length;
    public bool HasNotEmptyToken() => HasToken() && _split[_index].Length > 0;
    public void Next() => _index++;

    public int CurrentTokenLength()
    {
        if (!HasToken()) return -1;
        var s = CurrentToken();
        if (_model.SbcCaseWorkaround)
        {
            s = Regex.Replace(s, "[^ \\x00-\\xff]", "xx");
        }
        return s.Length;
    }

    public string GetString()
    {
        var e = _sb.ToString();
        if (string.IsNullOrWhiteSpace(e))
        {
            e = e.Trim();
        }
        return EndsWithNextLine ? e + "\n" : e;
    }

    public string GetOriginalString() => EndsWithNextLine ? _originalText + "\n" : _originalText;

    public string GetToken(int tokenIndex)
    {
        var currentIndex = 0;
        for (int i = 0; i < _split.Length; i++)
        {
            var s = _split[i];
            if (IsSeparator(s)) continue;
            if (currentIndex == tokenIndex) return s;
            currentIndex++;
        }
        return string.Empty;
    }

    public void Append(string text) => _sb.Append(text);
}
