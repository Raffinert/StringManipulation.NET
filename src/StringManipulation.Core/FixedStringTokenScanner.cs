namespace StringManipulation.Core;

/// <summary>
/// Splits input into tokens by fixed string separators, preserving separators as tokens.
/// Ported from FixedStringTokenScanner in the IntelliJ plugin.
/// </summary>
public static class FixedStringTokenScanner
{
    public static List<string> SplitToFixedStringTokensAndOtherTokens(string input, int? maxSeparators, params string[] separators) =>
        new Run(input, maxSeparators, separators).Split();

    private sealed class Run
    {
        private readonly string _input;
        private readonly int? _maxSeparators;
        private readonly string[] _separators;

        private int _scanIndex;
        private readonly List<string> _result = new();
        private readonly System.Text.StringBuilder _other = new();
        private bool _lastTokenWasSpaceSeparator;
        private int _separatorsFound;

        public Run(string input, int? maxSeparators, string[] separators)
        {
            _input = input ?? string.Empty;
            _maxSeparators = maxSeparators;
            _separators = separators ?? System.Array.Empty<string>();
        }

        public List<string> Split()
        {
            while (_scanIndex < _input.Length)
            {
                if (_maxSeparators >= 0 && _separatorsFound >= _maxSeparators)
                {
                    var tail = _input.Substring(_scanIndex);
                    if (_lastTokenWasSpaceSeparator)
                    {
                        tail = tail.TrimStart(' ');
                    }
                    _result.Add(tail);
                    return _result;
                }

                _scanIndex += MatchFixedOrAppendOther();
            }

            StoreOtherToken();
            return _result;
        }

        private int MatchFixedOrAppendOther()
        {
            foreach (var separator in _separators.Where(s => !string.IsNullOrEmpty(s)))
            {
                if (_input.AsSpan(_scanIndex).StartsWith(separator))
                {
                    StoreOtherToken();
                    if (_result.Count == 0 && separator == " ")
                    {
                        return separator.Length;
                    }

                    if (!_lastTokenWasSpaceSeparator)
                    {
                        _result.Add(separator);
                        _separatorsFound++;
                        if (separator == " ")
                        {
                            _lastTokenWasSpaceSeparator = true;
                        }
                    }
                    return separator.Length;
                }
            }

            _other.Append(_input[_scanIndex]);
            return 1;
        }

        private void StoreOtherToken()
        {
            if (_other.Length == 0 && _lastTokenWasSpaceSeparator)
            {
                _lastTokenWasSpaceSeparator = false;
                return;
            }

            if (_other.Length > 0)
            {
                _result.Add(_other.ToString());
                _other.Clear();
            }
            _lastTokenWasSpaceSeparator = false;
        }
    }
}
