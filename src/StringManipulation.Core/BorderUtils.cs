namespace StringManipulation.Core;

public static class BorderUtils
{
    public static string ToMarkdownTable(string input, char delimiter = ',')
    {
        var rows = input.Replace("\r\n", "\n").Split('\n').Select(r => r.Split(delimiter)).ToList();
        if (rows.Count == 0) return input;
        var widths = new int[rows.Max(r => r.Length)];
        for (int c = 0; c < widths.Length; c++)
        {
            widths[c] = rows.Max(r => c < r.Length ? r[c].Trim().Length : 0);
        }

        string FormatRow(string[] r) =>
            "| " + string.Join(" | ", widths.Select((w, idx) => idx < r.Length ? r[idx].Trim().PadRight(w) : new string(' ', w))) + " |";

        var header = FormatRow(rows[0]);
        var separator = "| " + string.Join(" | ", widths.Select(w => new string('-', Math.Max(3, w)))) + " |";
        var body = rows.Skip(1).Select(FormatRow);

        return string.Join(Environment.NewLine, new[] { header, separator }.Concat(body));
    }
}
