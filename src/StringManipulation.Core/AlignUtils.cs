namespace StringManipulation.Core;

public static class AlignUtils
{
    public static string AlignColumns(string input, char delimiter = '\t', bool trim = true)
    {
        var lines = input.Replace("\r\n", "\n").Split('\n');
        var cells = lines.Select(l => l.Split(delimiter)).ToList();
        if (cells.Count == 0) return input;

        var widths = new int[cells.Max(c => c.Length)];
        for (int col = 0; col < widths.Length; col++)
        {
            widths[col] = cells.Max(row => col < row.Length ? (trim ? row[col].Trim().Length : row[col].Length) : 0);
        }

        var aligned = cells.Select(row =>
        {
            var padded = new List<string>();
            for (int col = 0; col < widths.Length; col++)
            {
                var cell = col < row.Length ? (trim ? row[col].Trim() : row[col]) : string.Empty;
                padded.Add(cell.PadRight(widths[col]));
            }
            return string.Join(" ", padded).TrimEnd();
        });

        return string.Join(Environment.NewLine, aligned);
    }
}
