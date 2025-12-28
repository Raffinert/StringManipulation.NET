using System.Text.RegularExpressions;

namespace StringManipulation.Core;

public static class FilterUtils
{
    public static string TrimLines(string input, bool leading, bool trailing)
    {
        var lines = input.Replace("\r\n", "\n").Split('\n');
        var processed = lines.Select(l =>
        {
            if (leading && trailing) return l.Trim();
            if (leading) return l.TrimStart();
            if (trailing) return l.TrimEnd();
            return l;
        });
        return string.Join(Environment.NewLine, processed);
    }

    public static string CollapseWhitespace(string input) =>
        Regex.Replace(input, "\\s+", " ").Trim();

    public static string RemoveEmptyLines(string input, bool consecutiveOnly = false)
    {
        var lines = input.Replace("\r\n", "\n").Split('\n');
        if (consecutiveOnly)
        {
            var result = new List<string>();
            bool lastEmpty = false;
            foreach (var line in lines)
            {
                var empty = string.IsNullOrWhiteSpace(line);
                if (empty && lastEmpty) continue;
                result.Add(line);
                lastEmpty = empty;
            }
            return string.Join(Environment.NewLine, result);
        }
        else
        {
            return string.Join(Environment.NewLine, lines.Where(l => !string.IsNullOrWhiteSpace(l)));
        }
    }

    public static string RemoveDuplicates(string input)
    {
        var lines = input.Replace("\r\n", "\n").Split('\n');
        return string.Join(Environment.NewLine, lines.Distinct());
    }

    public static string KeepDuplicatesOnly(string input)
    {
        var lines = input.Replace("\r\n", "\n").Split('\n');
        var groups = lines.GroupBy(l => l);
        var result = groups.Where(g => g.Count() > 1).SelectMany(g => g);
        return string.Join(Environment.NewLine, result);
    }

    public static string Grep(string input, string pattern, bool invert = false)
    {
        var lines = input.Replace("\r\n", "\n").Split('\n');
        var regex = new Regex(pattern);
        var filtered = lines.Where(l => invert ? !regex.IsMatch(l) : regex.IsMatch(l));
        return string.Join(Environment.NewLine, filtered);
    }
}
