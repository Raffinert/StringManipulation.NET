namespace StringManipulation.Core;

public static class HierarchicalSortUtils
{
    public static string Sort(string input, char separator = '/')
    {
        var lines = input.Replace("\r\n", "\n").Split('\n');
        var sorted = lines.OrderBy(l => l.Split(separator), new SequenceComparer()).ToArray();
        return string.Join(Environment.NewLine, sorted);
    }

    private class SequenceComparer : IComparer<string[]>
    {
        public int Compare(string[]? x, string[]? y)
        {
            if (x == null || y == null) return 0;
            var len = Math.Min(x.Length, y.Length);
            for (int i = 0; i < len; i++)
            {
                var cmp = string.Compare(x[i], y[i], StringComparison.Ordinal);
                if (cmp != 0) return cmp;
            }
            return x.Length.CompareTo(y.Length);
        }
    }
}
