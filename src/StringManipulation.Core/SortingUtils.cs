namespace StringManipulation.Core;

public static class SortingUtils
{
    public static string SortLines(string input, StringComparison comparison, bool descending = false)
    {
        var lines = SplitLines(input);
        var comparer = comparison == StringComparison.OrdinalIgnoreCase
            ? StringComparer.OrdinalIgnoreCase
            : StringComparer.Ordinal;
        var sorted = descending
            ? lines.OrderByDescending(l => l, comparer)
            : lines.OrderBy(l => l, comparer);
        return string.Join(Environment.NewLine, sorted);
    }

    public static string SortByLength(string input, bool descending = false)
    {
        var lines = SplitLines(input);
        var sorted = descending
            ? lines.OrderByDescending(l => l.Length)
            : lines.OrderBy(l => l.Length);
        return string.Join(Environment.NewLine, sorted);
    }

    public static string ReverseLines(string input)
    {
        var lines = SplitLines(input).ToList();
        lines.Reverse();
        return string.Join(Environment.NewLine, lines);
    }

    public static string ShuffleLines(string input)
    {
        var lines = SplitLines(input).ToArray();
        var rng = new Random();
        for (int i = lines.Length - 1; i > 0; i--)
        {
            var j = rng.Next(i + 1);
            (lines[i], lines[j]) = (lines[j], lines[i]);
        }
        return string.Join(Environment.NewLine, lines);
    }

    private static IEnumerable<string> SplitLines(string input) =>
        input.Replace("\r\n", "\n").Split('\n');
}
