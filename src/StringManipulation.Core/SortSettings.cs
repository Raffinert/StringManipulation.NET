namespace StringManipulation.Core;

public class SortSettings
{
    public enum BaseComparator
    {
        Normal,
        Natural,
        LocaleCollator
    }

    public BaseComparator Comparator { get; set; } = BaseComparator.Natural;
    public bool Descending { get; set; }

    public IComparer<string> GetStringComparer()
    {
        var comparer = Comparator switch
        {
            BaseComparator.Normal => StringComparer.Ordinal,
            BaseComparator.LocaleCollator => StringComparer.CurrentCulture,
            _ => StringComparer.OrdinalIgnoreCase
        };

        if (!Descending) return comparer;
        return Comparer<string>.Create((a, b) => comparer.Compare(b, a));
    }
}

public sealed class SortLine : IComparable<SortLine>
{
    private readonly string _value;
    private readonly SortSettings _settings;

    public SortLine(string value, SortSettings settings)
    {
        _value = value ?? string.Empty;
        _settings = settings;
    }

    public int CompareTo(SortLine? other)
    {
        if (other == null) return 1;
        return _settings.GetStringComparer().Compare(_value, other._value);
    }

    public string TextForComparison() => _value;
}

public sealed class SortException : Exception
{
    public SortException(string message, Exception? inner = null) : base(message, inner) { }
}
