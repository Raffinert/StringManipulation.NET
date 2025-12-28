using StringManipulation.Core;

if (args.Length == 0 || args.Contains("--help") || args.Contains("-h"))
{
    PrintHelp();
    return;
}

var input = Console.In.ReadToEnd();
if (string.IsNullOrEmpty(input))
{
    Console.Error.WriteLine("No input provided. Pipe text to stdin.");
    return;
}

var command = args[0].ToLowerInvariant();
switch (command)
{
    case "switch":
    case "case":
        var styleArg = args.Skip(1).FirstOrDefault();
        if (!Enum.TryParse<Style>(styleArg ?? string.Empty, true, out var target))
        {
            Console.Error.WriteLine($"Unknown style '{styleArg}'.");
            return;
        }
        Console.Write(target.Transform(input));
        break;
    case "encode":
        HandleEncode(args.Skip(1).ToArray(), input);
        break;
    case "decode":
        HandleDecode(args.Skip(1).ToArray(), input);
        break;
    case "timestamp":
        HandleTimestamp(args.Skip(1).ToArray(), input);
        break;
    case "escape":
        HandleEscape(args.Skip(1).ToArray(), input);
        break;
    case "unescape":
        HandleUnescape(args.Skip(1).ToArray(), input);
        break;
    case "sort":
        HandleSort(args.Skip(1).ToArray(), input);
        break;
    case "filter":
        HandleFilter(args.Skip(1).ToArray(), input);
        break;
    case "increment":
        HandleIncrement(args.Skip(1).ToArray(), input);
        break;
    case "quote":
        HandleQuote(args.Skip(1).ToArray(), input);
        break;
    case "pathsep":
        HandlePath(args.Skip(1).ToArray(), input);
        break;
    case "convert":
        HandleConvert(args.Skip(1).ToArray(), input);
        break;
    case "json":
        HandleJson(args.Skip(1).ToArray(), input);
        break;
    case "yaml":
        HandleYaml(args.Skip(1).ToArray(), input);
        break;
    case "align":
        HandleAlign(args.Skip(1).ToArray(), input);
        break;
    case "columns":
        HandleColumns(args.Skip(1).ToArray(), input);
        break;
    case "border":
        HandleBorder(args.Skip(1).ToArray(), input);
        break;
    case "multireplace":
        HandleMultiReplace(args.Skip(1).ToArray(), input);
        break;
    default:
        Console.Error.WriteLine($"Unknown command '{command}'.");
        PrintHelp();
        break;
}

static void PrintHelp()
{
    Console.WriteLine("StringManipulation CLI");
    Console.WriteLine("Usage: stringmanip <command> [options]");
    Console.WriteLine();
    Console.WriteLine("Commands:");
    Console.WriteLine("  switch|case <Style>   Convert stdin text to the given style");
    Console.WriteLine("  encode <mode>         md5|sha1|sha256|sha512|sha3-256|sha3-512|base64|hex|url|unicode");
    Console.WriteLine("  decode <mode>         base64|hex|url|unicode");
    Console.WriteLine("  timestamp <mode>      iso-to-epoch | epoch-to-iso");
    Console.WriteLine("  escape <mode>         java|js|csharp|csharp-verbatim|csharp-interpolated|csharp-raw|json|html|xml|php|sql");
    Console.WriteLine("  unescape <mode>       java|js|csharp|csharp-verbatim|csharp-interpolated|json|html|xml|php");
    Console.WriteLine("  sort <mode>           asc|desc|length-asc|length-desc|reverse|shuffle");
    Console.WriteLine("  filter <mode>         trim|trim-leading|trim-trailing|collapse-ws|remove-empty|remove-empty-consecutive|dedupe|dupes-only|grep <regex>|invert-grep <regex>");
    Console.WriteLine("  increment <delta>     increment all numbers by delta");
    Console.WriteLine("  quote <mode>          swap-double-single|swap-double-backtick|swap-single-backtick|shift");
    Console.WriteLine("  pathsep <mode>        win|unix|swap");
    Console.WriteLine("  convert <mode>        json-to-yaml | yaml-to-json");
    Console.WriteLine("  json <mode>           minify | pretty");
    Console.WriteLine("  yaml <mode>           minify | pretty");
    Console.WriteLine("  align <delimiter>     align columns by delimiter (default tab)");
    Console.WriteLine("  columns <delim> [col] align columns and optionally sort by column index (0-based)");
    Console.WriteLine("  border <delimiter>    render markdown table from delimited text (default ',')");
    Console.WriteLine("  multireplace <file>   apply replace rules from json file");
    Console.WriteLine();
}

static void HandleEncode(string[] args, string input)
{
    if (args.Length == 0) { Console.Error.WriteLine("encode requires a mode."); return; }
    switch (args[0].ToLowerInvariant())
    {
        case "md5": Console.Write(EncodingUtils.ToMd5Hex(input)); break;
        case "sha1": Console.Write(EncodingUtils.ToSha1Hex(input)); break;
        case "sha256": Console.Write(EncodingUtils.ToSha256Hex(input)); break;
        case "sha512": Console.Write(EncodingUtils.ToSha512Hex(input)); break;
        case "sha3-256": Console.Write(EncodingUtils.ToSha3_256Hex(input)); break;
        case "sha3-512": Console.Write(EncodingUtils.ToSha3_512Hex(input)); break;
        case "base64": Console.Write(EncodingUtils.Base64Encode(input)); break;
        case "hex": Console.Write(EncodingUtils.HexEncode(input)); break;
        case "url": Console.Write(EncodingUtils.UrlEncode(input)); break;
        case "unicode": Console.Write(StringUtil.NonAsciiToUnicode(input)); break;
        default: Console.Error.WriteLine($"Unknown encode mode '{args[0]}'."); break;
    }
}

static void HandleDecode(string[] args, string input)
{
    if (args.Length == 0) { Console.Error.WriteLine("decode requires a mode."); return; }
    switch (args[0].ToLowerInvariant())
    {
        case "base64": Console.Write(EncodingUtils.Base64Decode(input)); break;
        case "hex": Console.Write(EncodingUtils.HexDecode(input)); break;
        case "url": Console.Write(EncodingUtils.UrlDecode(input)); break;
        case "unicode": Console.Write(StringUtil.EscapedUnicodeToString(input)); break;
        default: Console.Error.WriteLine($"Unknown decode mode '{args[0]}'."); break;
    }
}

static void HandleTimestamp(string[] args, string input)
{
    if (args.Length == 0) { Console.Error.WriteLine("timestamp iso-to-epoch|epoch-to-iso"); return; }
    switch (args[0].ToLowerInvariant())
    {
        case "iso-to-epoch": Console.Write(EncodingUtils.IsoToEpochMilliseconds(input.Trim()).ToString()); break;
        case "epoch-to-iso":
            if (long.TryParse(input.Trim(), out var millis)) Console.Write(EncodingUtils.EpochMillisecondsToIso(millis));
            else Console.Error.WriteLine("Input must be a number.");
            break;
        default: Console.Error.WriteLine($"Unknown timestamp mode '{args[0]}'."); break;
    }
}

static void HandleEscape(string[] args, string input)
{
    if (args.Length == 0) { Console.Error.WriteLine("escape requires a mode."); return; }
    switch (args[0].ToLowerInvariant())
    {
        case "java":
        case "js":
        case "javascript":
        case "csharp":
            Console.Write(EscapingUtils.EscapeCSharpRegular(input)); break;
        case "csharp-verbatim":
            Console.Write(EscapingUtils.EscapeCSharpVerbatim(input)); break;
        case "csharp-interpolated":
            Console.Write(EscapingUtils.EscapeCSharpInterpolated(input)); break;
        case "csharp-raw":
            Console.Write(EscapingUtils.EscapeCSharpRaw(input)); break;
        case "json": Console.Write(EscapingUtils.EscapeJson(input)); break;
        case "html": Console.Write(EscapingUtils.EscapeHtml(input)); break;
        case "xml": Console.Write(EscapingUtils.EscapeXml(input)); break;
        case "php": Console.Write(EscapingUtils.EscapePhp(input)); break;
        case "sql": Console.Write(EscapingUtils.EscapeSql(input)); break;
        default: Console.Error.WriteLine($"Unknown escape mode '{args[0]}'."); break;
    }
}

static void HandleUnescape(string[] args, string input)
{
    if (args.Length == 0) { Console.Error.WriteLine("unescape requires a mode."); return; }
    switch (args[0].ToLowerInvariant())
    {
        case "java":
        case "js":
        case "javascript":
        case "csharp":
            Console.Write(EscapingUtils.UnescapeCStyle(input)); break;
        case "csharp-verbatim":
            Console.Write(EscapingUtils.UnescapeCSharpVerbatim(input)); break;
        case "csharp-interpolated":
            Console.Write(EscapingUtils.UnescapeCSharpInterpolated(input)); break;
        case "json": Console.Write(EscapingUtils.UnescapeJson(input)); break;
        case "html": Console.Write(EscapingUtils.UnescapeHtml(input)); break;
        case "xml": Console.Write(EscapingUtils.UnescapeXml(input)); break;
        case "php": Console.Write(EscapingUtils.UnescapePhp(input)); break;
        default: Console.Error.WriteLine($"Unknown unescape mode '{args[0]}'."); break;
    }
}

static void HandleSort(string[] args, string input)
{
    if (args.Length == 0) { Console.Error.WriteLine("sort requires a mode."); return; }
    var mode = args[0].ToLowerInvariant();
    string result = mode switch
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
    Console.Write(result);
}

static void HandleFilter(string[] args, string input)
{
    if (args.Length == 0) { Console.Error.WriteLine("filter requires a mode."); return; }
    var mode = args[0].ToLowerInvariant();
    switch (mode)
    {
        case "trim": Console.Write(FilterUtils.TrimLines(input, true, true)); break;
        case "trim-leading": Console.Write(FilterUtils.TrimLines(input, true, false)); break;
        case "trim-trailing": Console.Write(FilterUtils.TrimLines(input, false, true)); break;
        case "collapse-ws": Console.Write(FilterUtils.CollapseWhitespace(input)); break;
        case "remove-empty": Console.Write(FilterUtils.RemoveEmptyLines(input)); break;
        case "remove-empty-consecutive": Console.Write(FilterUtils.RemoveEmptyLines(input, consecutiveOnly: true)); break;
        case "dedupe": Console.Write(FilterUtils.RemoveDuplicates(input)); break;
        case "dupes-only": Console.Write(FilterUtils.KeepDuplicatesOnly(input)); break;
        case "grep":
            if (args.Length < 2) { Console.Error.WriteLine("filter grep <regex>"); return; }
            Console.Write(FilterUtils.Grep(input, args[1])); break;
        case "invert-grep":
            if (args.Length < 2) { Console.Error.WriteLine("filter invert-grep <regex>"); return; }
            Console.Write(FilterUtils.Grep(input, args[1], invert: true)); break;
        default: Console.Error.WriteLine($"Unknown filter mode '{mode}'."); break;
    }
}

static void HandleIncrement(string[] args, string input)
{
    if (args.Length == 0 || !int.TryParse(args[0], out var delta))
    {
        Console.Error.WriteLine("increment requires integer delta.");
        return;
    }
    Console.Write(IncrementUtils.IncrementNumbers(input, delta));
}

static void HandleQuote(string[] args, string input)
{
    if (args.Length == 0) { Console.Error.WriteLine("quote requires a mode."); return; }
    var mode = args[0].ToLowerInvariant();
    var result = mode switch
    {
        "swap-double-single" => QuoteUtils.SwapQuotes(input, '"', '\''),
        "swap-double-backtick" => QuoteUtils.SwapQuotes(input, '"', '`'),
        "swap-single-backtick" => QuoteUtils.SwapQuotes(input, '\'', '`'),
        "shift" => QuoteUtils.ShiftQuotes(input),
        _ => input
    };
    Console.Write(result);
}

static void HandlePath(string[] args, string input)
{
    if (args.Length == 0) { Console.Error.WriteLine("pathsep requires mode."); return; }
    var mode = args[0].ToLowerInvariant();
    var result = mode switch
    {
        "win" => PathUtils.ToWindowsSeparators(input),
        "unix" => PathUtils.ToUnixSeparators(input),
        "swap" => PathUtils.SwapSeparators(input),
        _ => input
    };
    Console.Write(result);
}

static void HandleConvert(string[] args, string input)
{
    if (args.Length == 0) { Console.Error.WriteLine("convert requires mode."); return; }
    var mode = args[0].ToLowerInvariant();
    switch (mode)
    {
        case "json-to-yaml": Console.Write(ConversionUtils.JsonToYaml(input)); break;
        case "yaml-to-json": Console.Write(ConversionUtils.YamlToJson(input)); break;
        default: Console.Error.WriteLine($"Unknown convert mode '{mode}'."); break;
    }
}

static void HandleJson(string[] args, string input)
{
    if (args.Length == 0) { Console.Error.WriteLine("json <minify|pretty>"); return; }
    var mode = args[0].ToLowerInvariant();
    Console.Write(mode == "pretty" ? JsonYamlUtils.PrettyJson(input) : JsonYamlUtils.MinifyJson(input));
}

static void HandleYaml(string[] args, string input)
{
    if (args.Length == 0) { Console.Error.WriteLine("yaml <minify|pretty>"); return; }
    var mode = args[0].ToLowerInvariant();
    Console.Write(mode == "pretty" ? JsonYamlUtils.PrettyYaml(input) : JsonYamlUtils.MinifyYaml(input));
}

static void HandleAlign(string[] args, string input)
{
    char delimiter = args.Length > 0 ? args[0][0] : '\t';
    Console.Write(AlignUtils.AlignColumns(input, delimiter));
}

static void HandleColumns(string[] args, string input)
{
    var delimiter = args.Length > 0 ? args[0] : "\t";
    var model = new ColumnAlignerModel(delimiter);

    if (args.Length > 1 && int.TryParse(args[1], out var col))
    {
        // ColumnAlignerModel uses 1-based sort column indices
        model.ColumnSortOrder = (col + 1).ToString();
    }

    var aligner = new ColumnAligner(model);
    Console.Write(aligner.Align(input));
}

static void HandleBorder(string[] args, string input)
{
    char delimiter = args.Length > 0 ? args[0][0] : ',';
    Console.Write(BorderUtils.ToMarkdownTable(input, delimiter));
}

static void HandleMultiReplace(string[] args, string input)
{
    if (args.Length == 0)
    {
        Console.Error.WriteLine("multireplace <path-to-rules.json>");
        return;
    }
    var model = MultiReplace.Load(args[0]);
    Console.Write(MultiReplace.Apply(input, model));
}
