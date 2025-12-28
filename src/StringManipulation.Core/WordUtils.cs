using System.Globalization;
using System.Text;

namespace StringManipulation.Core;

internal static class WordUtils
{
    public static readonly char[] Delimiters = ['\'', '"', ' '];

    public static string CapitalizeFully(string input, char delimiter)
    {
        if (string.IsNullOrEmpty(input)) return input;
        var parts = input.Split(delimiter);
        for (var i = 0; i < parts.Length; i++)
        {
            parts[i] = Capitalize(parts[i].ToLower(CultureInfo.InvariantCulture));
        }
        return string.Join(delimiter.ToString(), parts);
    }

    public static string CapitalizeFirst(string input, char[] delimiters)
    {
        if (string.IsNullOrEmpty(input)) return input;
        var delimiterSet = new HashSet<char>(delimiters);
        var sb = new StringBuilder(input.Length);
        var capitalizeNext = true;
        var done = false;

        for (int i = 0; i < input.Length; i++)
        {
            var c = input[i];
            if (delimiterSet.Contains(c))
            {
                capitalizeNext = true;
                sb.Append(c);
            }
            else if (!done && capitalizeNext && char.IsLower(c))
            {
                sb.Append(char.ToUpper(c));
                capitalizeNext = false;
                done = true;
            }
            else
            {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }

    private static string Capitalize(string word)
    {
        if (string.IsNullOrEmpty(word)) return word;
        if (word.Length == 1) return word.ToUpperInvariant();
        return char.ToUpperInvariant(word[0]) + word.Substring(1);
    }
}
