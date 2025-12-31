using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace StringManipulation.Core;

/// <summary>
/// Core string helpers translated from the IntelliJ plugin.
/// </summary>
public static class StringUtil
{
    public const char EmptyChar = (char)0;
    private static readonly Regex Numbers = new("^[ ,.\\-+\\d]*\\d[ ,.\\-+\\d%]*$", RegexOptions.Compiled);

    public static string RemoveAllSpace(string input) =>
        string.IsNullOrEmpty(input) ? input : Regex.Replace(input, "\\s", string.Empty).Trim();

    public static string TrimAllSpace(string input) =>
        string.IsNullOrEmpty(input) ? input : Regex.Replace(input.Trim(), "\\s+", " ");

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

    public static bool IsQuoted(string input) =>
        !string.IsNullOrEmpty(input) &&
        input.Length > 2 &&
        (IsBorderChar(input, "\"") || IsBorderChar(input, "'"));

    public static bool IsBorderChar(string input, string borderChar) =>
        input.StartsWith(borderChar) && input.EndsWith(borderChar);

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

    public static string CamelToText(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        var settings = PluginState.Instance.CaseSwitchingSettings;
        var sb = new StringBuilder(input.Length);
        var lastChar = ' ';
        foreach (var c in input)
        {
            var current = c;
            var upperAfterLower = char.IsUpper(current) && char.IsLower(lastChar);
            var letterAfterDigit = settings.SeparatorAfterDigit && char.IsDigit(lastChar) && char.IsLetter(current);
            var digitAfterLetter = settings.SeparatorBeforeDigit && char.IsDigit(current) && char.IsLetter(lastChar);

            if (upperAfterLower)
            {
                sb.Append(' ');
                current = char.ToLowerInvariant(current);
            }
            else if ((letterAfterDigit || digitAfterLetter) && lastChar != ' ')
            {
                sb.Append(' ');
                current = char.ToLowerInvariant(current);
            }

            if (lastChar != ' ' || current != ' ')
                sb.Append(current);

            lastChar = c;
        }

        return sb.ToString();
    }

    public static string Capitalize(string word)
    {
        if (string.IsNullOrEmpty(word)) return word;
        if (word.Length == 1) return word.ToUpperInvariant();
        return char.ToUpperInvariant(word[0]) + word.Substring(1);
    }

    public static string CapitalizeFirstWord(string input, char[] delimiters)
    {
        if (string.IsNullOrEmpty(input)) return input;

        var delimiterSet = GenerateDelimiterSet(delimiters);
        var sb = new StringBuilder(input.Length);
        var capitalizeNext = true;
        var done = false;

        var index = 0;
        while (index < input.Length)
        {
            var codePoint = char.ConvertToUtf32(input, index);
            var codePointLength = char.IsSurrogatePair(input, index) ? 2 : 1;
            if (delimiterSet.Contains(codePoint))
            {
                capitalizeNext = true;
                sb.Append(char.ConvertFromUtf32(codePoint));
            }
            else if (!done && capitalizeNext && char.IsLower((char)codePoint))
            {
                sb.Append(char.ToUpper((char)codePoint));
                capitalizeNext = false;
                done = true;
            }
            else
            {
                sb.Append(char.ConvertFromUtf32(codePoint));
            }

            index += codePointLength;
        }

        return sb.ToString();
    }

    public static HashSet<int> GenerateDelimiterSet(char[] delimiters)
    {
        var delimiterHashSet = new HashSet<int>();
        if (delimiters is { Length: > 0 })
        {
            foreach (var delimiter in delimiters)
            {
                delimiterHashSet.Add(delimiter);
            }
            return delimiterHashSet;
        }

        delimiterHashSet.Add(' ');
        return delimiterHashSet;
    }

    public static string ToSoftCamelCase(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        var words = Regex.Split(input, "[\\s_]");
        for (var i = 0; i < words.Length; i++)
        {
            words[i] = Capitalize(words[i]);
        }
        return string.Concat(words);
    }

    public static string WordsToConstantCase(string input)
    {
        var sb = new StringBuilder(input.Length);
        var lastChar = 'a';
        foreach (var c in input)
        {
            var lastAppended = sb.Length > 0 ? sb[sb.Length - 1] : '\0';
            if (char.IsWhiteSpace(lastChar) && !char.IsWhiteSpace(c) && c != '_' && sb.Length > 0 && lastAppended != '_')
            {
                sb.Append('_');
            }
            if (!char.IsWhiteSpace(c))
            {
                sb.Append(char.ToUpperInvariant(c));
            }
            lastChar = c;
        }
        if (char.IsWhiteSpace(lastChar))
        {
            sb.Append('_');
        }
        return sb.ToString();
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

    public static string ToDotCase(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        var settings = PluginState.Instance.CaseSwitchingSettings;
        var sb = new StringBuilder(input.Length);
        var lastChar = ' ';

        foreach (var c in input)
        {
            var upperAfterLower = char.IsLower(lastChar) && char.IsUpper(c);
            var previousWhitespace = char.IsWhiteSpace(lastChar);
            var lastNotDot = sb.Length > 0 && sb[sb.Length - 1] != '.';
            if (lastNotDot && (upperAfterLower || previousWhitespace))
            {
                sb.Append('.');
            }
            else if ((settings.SeparatorAfterDigit && char.IsDigit(lastChar) && char.IsLetter(c)) ||
                     (settings.SeparatorBeforeDigit && char.IsDigit(c) && char.IsLetter(lastChar)))
            {
                sb.Append('.');
            }

            if (c == '.' || c == '-' || c == '_')
            {
                sb.Append('.');
            }
            else if (!char.IsWhiteSpace(c))
            {
                sb.Append(char.ToLowerInvariant(c));
            }

            lastChar = c;
        }

        if (char.IsWhiteSpace(lastChar))
        {
            sb.Append('.');
        }

        return sb.ToString();
    }

    public static string WordsToHyphenCase(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        var sb = new StringBuilder(input.Length);
        var lastChar = 'a';
        foreach (var c in input)
        {
            var lastAppended = sb.Length > 0 ? sb[sb.Length - 1] : '\0';
            if (char.IsWhiteSpace(lastChar) && !char.IsWhiteSpace(c) && c != '-' && sb.Length > 0 && lastAppended != '-')
            {
                sb.Append('-');
            }

            if (c == '_' || c == '.')
            {
                sb.Append('-');
            }
            else if (!char.IsWhiteSpace(c))
            {
                sb.Append(char.ToLowerInvariant(c));
            }

            lastChar = c;
        }
        if (char.IsWhiteSpace(lastChar))
        {
            sb.Append('-');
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

    public static int IndexOfAnyButWhitespace(string input)
    {
        if (string.IsNullOrEmpty(input)) return input?.Length ?? 0;
        for (int i = 0; i < input.Length; i++)
        {
            if (!char.IsWhiteSpace(input[i])) return i;
        }
        return input.Length;
    }

    public static string SubstringUntilSpecialCharacter(string input)
    {
        var firstIndex = -1;
        var chars = input.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            var c = chars[i];
            if (!char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c) && !IsSeparator(c) && firstIndex != -1)
            {
                return input.Substring(firstIndex, i - firstIndex);
            }
            if ((char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || IsSeparator(c)) && firstIndex == -1)
            {
                firstIndex = i;
            }
        }
        return input;
    }

    public static bool IsSeparator(char c) => c == '.' || c == '-' || c == '_';

    public static bool ContainsOnlyLettersAndDigits(string input)
    {
        foreach (var c in input)
        {
            if (!char.IsLetterOrDigit(c)) return false;
        }
        return true;
    }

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

    public static List<string> SplitToTokensBySpace(string input)
    {
        var result = new List<string>();
        var chars = input.ToCharArray();
        var whitespaceStart = -1;
        var tokenStart = -1;

        for (int i = 0; i < chars.Length; i++)
        {
            var c = chars[i];
            if (c == ' ')
            {
                if (whitespaceStart == -1) whitespaceStart = i;
                if (tokenStart != -1)
                {
                    result.Add(new string(chars, tokenStart, i - tokenStart));
                    tokenStart = -1;
                }
            }
            else
            {
                if (whitespaceStart != -1)
                {
                    result.Add(new string(chars, whitespaceStart, i - whitespaceStart));
                    whitespaceStart = -1;
                }
                if (tokenStart == -1) tokenStart = i;
            }
        }

        if (tokenStart != -1)
        {
            result.Add(new string(chars, tokenStart, chars.Length - tokenStart));
        }
        if (whitespaceStart != -1)
        {
            result.Add(new string(chars, whitespaceStart, chars.Length - whitespaceStart));
        }

        return result;
    }

    public static string ToSpringEnvVariable(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        var parts = input.Split('.');
        var cleaned = parts
            .Select(p => p.Trim().Replace("-", string.Empty).Replace("_", string.Empty))
            .ToArray();
        return string.Join("_", cleaned).ToUpperInvariant();
    }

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
        if (matches.Count == 0) return [input];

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

    /// <summary>
    /// Rough equivalent of Apache commons StringUtils.splitByCharacterTypeCamelCase.
    /// </summary>
    private static string[] SplitByCharacterTypeCamelCase(string input)
    {
        if (string.IsNullOrEmpty(input)) return [];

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

    public static string RightAlignNumber(string input, int width)
    {
        if (width <= 0) return input;
        if (!IsNumber(input)) return input;
        return RightAlign(input, width);
    }
}
