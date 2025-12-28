using System.Text.RegularExpressions;

namespace StringManipulation.Core;

public static class IncrementUtils
{
    private static readonly Regex NumberRegex = new Regex(@"-?\d+", RegexOptions.Compiled);

    public static string IncrementNumbers(string input, int delta)
    {
        return NumberRegex.Replace(input, m =>
        {
            if (int.TryParse(m.Value, out var num))
            {
                return (num + delta).ToString();
            }
            return m.Value;
        });
    }
}
