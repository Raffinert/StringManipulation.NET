namespace StringManipulation.Core;

public static class QuickTransform
{
    public static string Transform(string input, TransformOperation op, string mode, string parameter)
    {
        mode = (mode ?? string.Empty).ToLowerInvariant();
        switch (op)
        {
            case TransformOperation.Escape:
                return mode switch
                {
                    "java" or "js" or "javascript" or "csharp" => EscapingUtils.EscapeCSharpRegular(input),
                    "csharp-verbatim" => EscapingUtils.EscapeCSharpVerbatim(input),
                    "csharp-interpolated" => EscapingUtils.EscapeCSharpInterpolated(input),
                    "csharp-raw" => EscapingUtils.EscapeCSharpRaw(input),
                    "json" => EscapingUtils.EscapeJson(input),
                    "html" => EscapingUtils.EscapeHtml(input),
                    "xml" => EscapingUtils.EscapeXml(input),
                    "php" => EscapingUtils.EscapePhp(input),
                    "sql" => EscapingUtils.EscapeSql(input),
                    _ => input
                };
            case TransformOperation.Unescape:
                return mode switch
                {
                    "java" or "js" or "javascript" or "csharp" => EscapingUtils.UnescapeCStyle(input),
                    "csharp-verbatim" => EscapingUtils.UnescapeCSharpVerbatim(input),
                    "csharp-interpolated" => EscapingUtils.UnescapeCSharpInterpolated(input),
                    "json" => EscapingUtils.UnescapeJson(input),
                    "html" => EscapingUtils.UnescapeHtml(input),
                    "xml" => EscapingUtils.UnescapeXml(input),
                    "php" => EscapingUtils.UnescapePhp(input),
                    _ => input
                };
            case TransformOperation.Sort:
                return mode switch
                {
                    "asc" => SortingUtils.SortLines(input, StringComparison.Ordinal),
                    "desc" => SortingUtils.SortLines(input, StringComparison.Ordinal, descending: true),
                    "length-asc" => SortingUtils.SortByLength(input, descending: false),
                    "length-desc" => SortingUtils.SortByLength(input, descending: true),
                    "reverse" => SortingUtils.ReverseLines(input),
                    "shuffle" => SortingUtils.ShuffleLines(input),
                    "hierarchical" => HierarchicalSortUtils.Sort(input),
                    _ => input
                };
            case TransformOperation.Filter:
                return mode switch
                {
                    "trim" => FilterUtils.TrimLines(input, true, true),
                    "trim-leading" => FilterUtils.TrimLines(input, true, false),
                    "trim-trailing" => FilterUtils.TrimLines(input, false, true),
                    "trim-all-spaces" => StringUtil.TrimAllSpace(input),
                    "collapse-ws" => FilterUtils.CollapseWhitespace(input),
                    "remove-empty" => FilterUtils.RemoveEmptyLines(input),
                    "remove-empty-consecutive" => FilterUtils.RemoveEmptyLines(input, consecutiveOnly: true),
                    "dedupe" => FilterUtils.RemoveDuplicates(input),
                    "dupes-only" => FilterUtils.KeepDuplicatesOnly(input),
                    "grep" => FilterUtils.Grep(input, parameter ?? string.Empty),
                    "invert-grep" => FilterUtils.Grep(input, parameter ?? string.Empty, invert: true),
                    "remove-all-spaces" => StringUtil.RemoveAllSpace(input),
                    "camel-to-text" => StringUtil.CamelToText(input),
                    _ => input
                };
            case TransformOperation.Increment:
                if (!int.TryParse(parameter, out var delta)) delta = 1;
                return IncrementUtils.IncrementNumbers(input, delta);
            case TransformOperation.Quote:
                return mode switch
                {
                    "swap-double-single" => QuoteUtils.SwapQuotes(input, '"', '\''),
                    "swap-double-backtick" => QuoteUtils.SwapQuotes(input, '"', '`'),
                    "swap-single-backtick" => QuoteUtils.SwapQuotes(input, '\'', '`'),
                    "shift" => QuoteUtils.ShiftQuotes(input),
                    _ => input
                };
            case TransformOperation.PathSeparators:
                return mode switch
                {
                    "win" => PathUtils.ToWindowsSeparators(input),
                    "unix" => PathUtils.ToUnixSeparators(input),
                    "swap" => PathUtils.SwapSeparators(input),
                    _ => input
                };
            case TransformOperation.Convert:
                return mode switch
                {
                    "json-to-yaml" => ConversionUtils.JsonToYaml(input),
                    "yaml-to-json" => ConversionUtils.YamlToJson(input),
                    _ => input
                };
            case TransformOperation.Json:
                return mode == "pretty"
                    ? JsonYamlUtils.PrettyJson(input)
                    : JsonYamlUtils.MinifyJson(input);
            case TransformOperation.Yaml:
                return mode == "pretty"
                    ? JsonYamlUtils.PrettyYaml(input)
                    : JsonYamlUtils.MinifyYaml(input);
            case TransformOperation.Align:
                var delim = string.IsNullOrEmpty(parameter)
                    ? '\t'
                    : string.Equals(parameter, "\\t", StringComparison.OrdinalIgnoreCase) ? '\t' : parameter[0];
                return AlignUtils.AlignColumns(input, delim);
            default:
                return input;
        }
    }
}

public enum TransformOperation
{
    Escape,
    Unescape,
    Sort,
    Filter,
    Increment,
    Quote,
    PathSeparators,
    Convert,
    Json,
    Yaml,
    Align,
}
