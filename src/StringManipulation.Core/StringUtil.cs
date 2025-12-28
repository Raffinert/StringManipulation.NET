using System.Text;
using System.Globalization;
using System.Text.RegularExpressions;

namespace StringManipulation.Core;

/// <summary>
/// Core string helpers translated from the IntelliJ plugin.
/// Only the operations required by Style conversion are implemented; add more as actions are ported.
/// </summary>
public static class StringUtil
{
    public const char EmptyChar = (char)0;
    private static readonly Regex Numbers = new("^[ ,.\\-+\\d]*\\d[ ,.\\-+\\d%]*$", RegexOptions.Compiled);

    public static string RemoveBorderQuotes(string input)
    {
        if (string.IsNullOrEmpty(input) || input.Length < 2)
            return input;

        if ((input.StartsWith("\"") && input.EndsWith("\"")) ||
            (input.StartsWith("'") && input.EndsWith("'")))
        {
            return input.Substring(1, input.Length - 2);
        }

        return input;
    }

    public static bool ContainsSeparatorBetweenLetters(string input, char separator)
    {
        var prev = '\0';
        for (var i = 0; i < input.Length; i++)
        {
            var c = input[i];
            if (c == separator && char.IsLetterOrDigit(prev) && NextIsLetterOrDigit(input, i))
            {
                return true;
            }
            prev = c;
        }
        return false;
    }

    public static string WordsAndHyphenAndCamelToConstantCase(string input)
    {
        var settings = PluginState.Instance.CaseSwitchingSettings;
        var containsLower = ContainsLowerCase(input);

        var sb = new StringBuilder();
        var previous = ' ';
        for (var i = 0; i < input.Length; i++)
        {
            var c = input[i];
            var uppercaseAfterLower = char.IsLower(previous) && char.IsUpper(c);
            var uppercaseAfterUpper = char.IsUpper(previous) && char.IsUpper(c);
            var nextLower = i + 1 < input.Length && char.IsLower(input[i + 1]);

            if (char.IsLetter(c) && char.IsLetter(previous) &&
                (uppercaseAfterLower || (containsLower && settings.PutSeparatorBetweenUpperCases && uppercaseAfterUpper && nextLower)))
            {
                sb.Append('_');
            }
            else if ((settings.SeparatorAfterDigit && char.IsDigit(previous) && char.IsLetter(c)) ||
                     (settings.SeparatorBeforeDigit && char.IsDigit(c) && char.IsLetter(previous)))
            {
                sb.Append('_');
            }

            if ((IsSeparator(c) || char.IsWhiteSpace(c)) && char.IsLetterOrDigit(previous) && NextIsLetterOrDigit(input, i))
            {
                sb.Append('_');
            }
            else
            {
                sb.Append(char.ToUpperInvariant(c));
            }

            previous = c;
        }

        return sb.ToString();
    }

    public static string ToCamelCase(string input)
    {
        var parts = SplitByCharacterTypeCamelCase(input);
        var firstWord = true;
        for (int i = 0; i < parts.Length; i++)
        {
            var word = parts[i];
            if (firstWord && StartsWithLetter(word))
            {
                parts[i] = word.ToLowerInvariant();
                firstWord = false;
                if (i > 1 && string.IsNullOrWhiteSpace(parts[i - 1]) && IsAllLetterOrDigit(parts[i - 2]))
                    parts[i - 1] = string.Empty;
            }
            else if (SpecialWord(word))
            {
                firstWord = true;
            }
            else
            {
                parts[i] = Capitalize(word.ToLowerInvariant());
                if (i > 1 && string.IsNullOrWhiteSpace(parts[i - 1]) && IsAllLetterOrDigit(parts[i - 2]))
                    parts[i - 1] = string.Empty;
            }
        }

        var joined = string.Concat(parts);
        joined = ReplaceSeparatorBetweenLetters(joined, '_', EmptyChar);
        joined = ReplaceSeparatorBetweenLetters(joined, '-', EmptyChar);
        joined = ReplaceSeparatorBetweenLetters(joined, '.', EmptyChar);
        return joined;
    }

    public static string Capitalize(string word)
    {
        if (string.IsNullOrEmpty(word)) return word;
        if (word.Length == 1) return word.ToUpperInvariant();
        return char.ToUpperInvariant(word[0]) + word.Substring(1);
    }

    public static string CapitalizeFirstWord2(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        var sb = new StringBuilder();
        var upperNext = true;
        foreach (var c in input)
        {
            if (char.IsLetter(c) && upperNext)
            {
                sb.Append(char.ToUpperInvariant(c));
                upperNext = false;
            }
            else
            {
                if (!char.IsLetterOrDigit(c))
                    upperNext = true;
                sb.Append(c);
            }
        }
        return sb.ToString();
    }

    public static string ReplaceSeparator(string input, char from, char to) =>
        input.Replace(from, to);

    public static string ReplaceSeparatorBetweenLetters(string input, char from, char to)
    {
        var sb = new StringBuilder();
        var last = ' ';
        for (int i = 0; i < input.Length; i++)
        {
            var c = input[i];
            if (c == from)
            {
                var lastDigit = char.IsDigit(last);
                var lastLetter = char.IsLetterOrDigit(last);
                var nextDigit = NextIsDigit(input, i);
                var nextLetter = NextIsLetterOrDigit(input, i);

                if (lastDigit && nextDigit)
                {
                    sb.Append(c);
                }
                else if (lastLetter && nextLetter)
                {
                    if (to != EmptyChar) sb.Append(to);
                }
                else
                {
                    sb.Append(c);
                }
            }
            else
            {
                sb.Append(c);
            }
            last = c;
        }
        return sb.ToString();
    }

    public static bool ContainsLowerCase(string input) => input.Any(char.IsLower);
    public static bool ContainsUpperCase(string input) => input.Any(char.IsUpper);
    public static bool ContainsUpperCaseAfterLowerCase(string input)
    {
        char prev = ' ';
        foreach (var c in input)
        {
            if (char.IsUpper(c) && char.IsLower(prev))
                return true;
            prev = c;
        }
        return false;
    }

    public static bool NoUpperCase(string input) => !ContainsUpperCase(input);
    public static bool NoLowerCase(string input) => !ContainsLowerCase(input);

    public static bool IsCapitalizedFirstButNotAll(string input)
    {
        if (input.Length == 0) return false;
        var firstCapital = false;
        var someUncapitalized = false;
        var afterSeparator = true;

        for (int index = 0; index < input.Length; index++)
        {
            var c = input[index];
            if (char.IsWhiteSpace(c))
            {
                afterSeparator = true;
                continue;
            }

            if (char.IsLower(c) && afterSeparator)
            {
                if (!firstCapital) return false;
                someUncapitalized = true;
                afterSeparator = false;
            }
            else if (char.IsUpper(c) && afterSeparator)
            {
                firstCapital = true;
                afterSeparator = false;
            }
        }
        return firstCapital && someUncapitalized;
    }

    public static bool FirstLetterUpperCase(string input)
    {
        foreach (var c in input)
        {
            if (char.IsLetter(c)) return char.IsUpper(c);
        }
        return false;
    }

    public static bool FirstLetterLowerCase(string input)
    {
        foreach (var c in input)
        {
            if (char.IsLetter(c)) return char.IsLower(c);
        }
        return false;
    }

    public static bool NoSeparators(string input, params char[] delimiters)
    {
        if (input.Length == 0) return true;
        var set = new HashSet<char>(delimiters);
        var letterFound = false;
        foreach (var c in input)
        {
            if (char.IsLetterOrDigit(c))
            {
                letterFound = true;
                continue;
            }
            if (letterFound && set.Contains(c))
                return false;
        }
        return true;
    }

    public static bool IsCapitalizedFully(string input, char separator)
    {
        var result = false;
        var prev = '\0';
        foreach (var c in input)
        {
            var shouldUpper = prev == 0 || prev == separator;
            if (!char.IsLetter(c))
            {
                prev = c;
                continue;
            }
            if ((shouldUpper && char.IsUpper(c)) || (!shouldUpper && char.IsLower(c)))
            {
                result = true;
            }
            else
            {
                return false;
            }
            prev = c;
        }
        return result;
    }

    public static string ReplaceSeparatorBetweenLetters(string input, char from) =>
        ReplaceSeparatorBetweenLetters(input, from, EmptyChar);

    public static string NonAsciiToUnicode(string input)
    {
        var sb = new StringBuilder(input.Length);
        foreach (var c in input)
        {
            if (c <= 127)
            {
                sb.Append(c);
            }
            else
            {
                sb.Append("\\u");
                sb.Append(((int)c).ToString("x4"));
            }
        }
        return sb.ToString();
    }

    public static string EscapedUnicodeToString(string input)
    {
        var parts = SplitPreserveAllTokens(input, "\\\\u[0-9a-fA-F]{4}");
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i].StartsWith("\\u", StringComparison.OrdinalIgnoreCase) && parts[i].Length == 6)
            {
                var value = Convert.ToInt32(parts[i].Substring(2), 16);
                parts[i] = ((char)value).ToString();
            }
        }
        return string.Concat(parts);
    }

    public static string[] SplitPreserveAllTokens(string input, string regex)
    {
        var matches = Regex.Matches(input, regex);
        if (matches.Count == 0) return new[] { input };

        var result = new List<string>();
        var index = 0;
        foreach (Match match in matches)
        {
            if (match.Index > index)
            {
                result.Add(input.Substring(index, match.Index - index));
            }
            result.Add(match.Value);
            index = match.Index + match.Length;
        }
        if (index < input.Length)
        {
            result.Add(input.Substring(index));
        }
        return result.ToArray();
    }

    private static bool NextIsDigit(string input, int index) =>
        index + 1 < input.Length && char.IsDigit(input[index + 1]);

    private static bool NextIsLetterOrDigit(string input, int index) =>
        index + 1 < input.Length && char.IsLetterOrDigit(input[index + 1]);

    private static bool StartsWithLetter(string word) =>
        word.Length > 0 && char.IsLetter(word[0]);

    private static bool IsAllLetterOrDigit(string word) => word.All(char.IsLetterOrDigit);

    private static bool SpecialWord(string word)
    {
        if (string.IsNullOrWhiteSpace(word)) return false;
        foreach (var c in word)
        {
            if (char.IsDigit(c) || char.IsLetter(c) || IsSeparator(c))
                return false;
        }
        return true;
    }

    private static bool IsSeparator(char c) => c == '.' || c == '-' || c == '_';

    /// <summary>
    /// Rough equivalent of Apache commons StringUtils.splitByCharacterTypeCamelCase.
    /// </summary>
    private static string[] SplitByCharacterTypeCamelCase(string input)
    {
        if (string.IsNullOrEmpty(input)) return Array.Empty<string>();

        var tokens = new List<string>();
        var token = new StringBuilder();
        var prevCategory = CharCategory(input[0]);
        token.Append(input[0]);

        for (int i = 1; i < input.Length; i++)
        {
            var c = input[i];
            var category = CharCategory(c);
            if (category == prevCategory)
            {
                token.Append(c);
            }
            else if (category == UnicodeCategory.LowercaseLetter && prevCategory == UnicodeCategory.UppercaseLetter)
            {
                // split before last upper to keep HTTPServer -> HTTP + Server
                var last = token[token.Length - 1];
                token.Length -= 1;
                if (token.Length > 0)
                    tokens.Add(token.ToString());
                token.Clear();
                token.Append(last);
                token.Append(c);
            }
            else
            {
                tokens.Add(token.ToString());
                token.Clear();
                token.Append(c);
            }
            prevCategory = category;
        }
        if (token.Length > 0) tokens.Add(token.ToString());
        return tokens.ToArray();
    }

    private static UnicodeCategory CharCategory(char c) => char.GetUnicodeCategory(c);

    public static bool IsNumber(string input) => Numbers.IsMatch(input);

    public static string RightAlign(string input, int width)
    {
        if (input.Length >= width) return input;
        return input.PadLeft(width);
    }
}
