namespace StringManipulation.Core;

/// <summary>
/// Finite state machine for case switching, ported from the IntelliJ plugin.
/// </summary>
public enum Style
{
    KebabLowercase,
    KebabUppercase,
    SnakeCase,
    CapitalizedSnakeCase,
    ScreamingSnakeCase,
    PascalCase,
    CamelCase,
    DotCase,
    WordLowercase,
    SentenceCase,
    WordCapitalized,
    SingleWordCapitalized,
    AllUpperCase,
    Unknown
}

public static class StyleExtensions
{
    public static string Transform(this Style target, string input)
    {
        if (input.IndexOfAny(LineBreaks) >= 0)
        {
            return TransformEachLine(target, input);
        }

        var from = StyleDetector.From(input);
        var transformed = target.Transform(from, input);

        if (NeedsNormalization(target) && PluginState.Instance.NormalizeCaseSwitching)
        {
            transformed = DiacriticsToAscii.ToPlain(transformed);
        }

        return transformed;
    }

    private static readonly char[] LineBreaks = ['\r', '\n'];

    /// <summary>
    /// Converts every line on its own, so a multi-line selection keeps its lines instead of
    /// being joined into one identifier. Line endings, indentation and blank lines are kept.
    /// </summary>
    private static string TransformEachLine(Style target, string input)
    {
        var result = new System.Text.StringBuilder(input.Length);
        var lineStart = 0;
        while (lineStart <= input.Length)
        {
            var lineEnd = input.IndexOfAny(LineBreaks, lineStart);
            if (lineEnd < 0)
            {
                lineEnd = input.Length;
            }

            result.Append(TransformLine(target, input.Substring(lineStart, lineEnd - lineStart)));
            if (lineEnd == input.Length)
            {
                break;
            }

            var breakLength = input[lineEnd] == '\r' && lineEnd + 1 < input.Length && input[lineEnd + 1] == '\n' ? 2 : 1;
            result.Append(input, lineEnd, breakLength);
            lineStart = lineEnd + breakLength;
        }

        return result.ToString();
    }

    private static string TransformLine(Style target, string line)
    {
        var start = 0;
        while (start < line.Length && char.IsWhiteSpace(line[start]))
        {
            start++;
        }

        var end = line.Length;
        while (end > start && char.IsWhiteSpace(line[end - 1]))
        {
            end--;
        }

        if (start == end)
        {
            return line;
        }

        return line.Substring(0, start) + target.Transform(line.Substring(start, end - start)) + line.Substring(end);
    }

    private static bool NeedsNormalization(Style style) =>
        style is Style.KebabLowercase or Style.KebabUppercase or Style.SnakeCase or Style.CapitalizedSnakeCase or Style.ScreamingSnakeCase
            or Style.PascalCase or Style.CamelCase or Style.DotCase or Style.WordLowercase or Style.SentenceCase or Style.WordCapitalized;

    private static string Transform(this Style target, Style from, string input) =>
        target switch
        {
            Style.KebabLowercase => StringUtil.ReplaceSeparator(StringUtil.WordsAndHyphenAndCamelToConstantCase(input).ToLowerInvariant(), '_', '-'),
            Style.KebabUppercase => StringUtil.ReplaceSeparator(StringUtil.WordsAndHyphenAndCamelToConstantCase(input), '_', '-'),
            Style.SnakeCase => from is Style.SnakeCase or Style.CapitalizedSnakeCase or Style.ScreamingSnakeCase
                ? input.ToLowerInvariant()
                : StringUtil.WordsAndHyphenAndCamelToConstantCase(input).ToLowerInvariant(),
            Style.CapitalizedSnakeCase => CapitalizeSnake(input, from),
            Style.ScreamingSnakeCase => StringUtil.WordsAndHyphenAndCamelToConstantCase(input),
            Style.PascalCase => StringUtil.Capitalize(StringUtil.ToCamelCase(input)),
            Style.CamelCase => from == Style.CamelCase ? input.Trim() : StringUtil.ToCamelCase(input),
            Style.DotCase => StringUtil.ReplaceSeparator(StringUtil.WordsAndHyphenAndCamelToConstantCase(input).ToLowerInvariant(), '_', '.'),
            Style.WordLowercase => StringUtil.ReplaceSeparator(StringUtil.WordsAndHyphenAndCamelToConstantCase(input).ToLowerInvariant(), '_', ' '),
            Style.SentenceCase => ToSentenceCase(input, from),
            Style.WordCapitalized => ToWordCapitalized(input, from),
            Style.SingleWordCapitalized => ToSingleWordCapitalized(input),
            Style.AllUpperCase => input.ToUpperInvariant(),
            _ => input
        };

    private static string CapitalizeSnake(string input, Style from) =>
        WordUtils.CapitalizeFully(Style.SnakeCase.Transform(from, input), '_');

    private static string ToSentenceCase(string input, Style from)
    {
        var lower = from == Style.WordLowercase ? input : Style.WordLowercase.Transform(from, input);
        return WordUtils.CapitalizeFirst(lower, WordUtils.Delimiters);
    }

    private static string ToWordCapitalized(string input, Style from)
    {
        var lower = (from == Style.WordLowercase || from == Style.WordCapitalized)
            ? input
            : Style.WordLowercase.Transform(from, input);
        return StringUtil.CapitalizeFirstWord2(lower);
    }

    private static string ToSingleWordCapitalized(string input)
    {
        var constant = StringUtil.WordsAndHyphenAndCamelToConstantCase(input).ToLowerInvariant();
        var collapsed = constant
            .Replace("_", string.Empty)
            .Replace("-", string.Empty)
            .Replace(".", string.Empty)
            .Replace(" ", string.Empty);
        return StringUtil.Capitalize(collapsed);
    }
}

public static class StyleDetector
{
    public static Style From(string input)
    {
        input = StringUtil.RemoveBorderQuotes(input).Trim();
        var underscore = StringUtil.ContainsSeparatorBetweenLetters(input, '_');
        var noUpper = StringUtil.NoUpperCase(input);
        var noLower = StringUtil.NoLowerCase(input);
        var noSeparators = StringUtil.NoSeparators(input, '.', '-', '_', ' ');
        var noSpecialSeparators = StringUtil.NoSeparators(input, '.', '-', '_');
        var containsUpperAfterLower = StringUtil.ContainsUpperCaseAfterLowerCase(input);
        var noSpace = StringUtil.NoSeparators(input, ' ');
        var dot = StringUtil.ContainsSeparatorBetweenLetters(input, '.');
        var hyphen = StringUtil.ContainsSeparatorBetweenLetters(input, '-');
        var noDot = !dot;
        var noHyphen = !hyphen;
        var noUnderscore = !underscore;

        if (underscore && noUpper && noSpace && noDot && noHyphen) return Style.SnakeCase;
        if (underscore && noLower && noSpace && noDot && noHyphen) return Style.ScreamingSnakeCase;
        if (underscore && noSpace && noDot && noHyphen && StringUtil.IsCapitalizedFully(input, '_')) return Style.CapitalizedSnakeCase;
        if (hyphen && noUpper && noSpace && noDot && noUnderscore) return Style.KebabLowercase;
        if (hyphen && noLower && noSpace && noDot && noUnderscore) return Style.KebabUppercase;
        if (dot && noSpace && noUnderscore && noHyphen) return Style.DotCase;
        if (noLower) return Style.AllUpperCase;

        var firstUpper = StringUtil.FirstLetterUpperCase(input);
        if (firstUpper && noSeparators && !StringUtil.ContainsUpperCase(input.Substring(1))) return Style.SingleWordCapitalized;
        if (firstUpper && noSeparators && noSpace && StringUtil.ContainsUpperCase(input.Substring(1))) return Style.PascalCase;
        var firstLower = StringUtil.FirstLetterLowerCase(input);
        if (firstLower && containsUpperAfterLower && noSeparators && noSpace) return Style.CamelCase;
        if (noUpper && noSpecialSeparators) return Style.WordLowercase;
        var hasSpace = input.Contains(" ");
        if (StringUtil.IsCapitalizedFirstButNotAll(input) && hasSpace) return Style.SentenceCase;
        if (firstUpper && !noSpace) return Style.WordCapitalized;
        return Style.Unknown;
    }
}
