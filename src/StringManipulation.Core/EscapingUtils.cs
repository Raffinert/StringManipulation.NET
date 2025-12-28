using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Web;

namespace StringManipulation.Core;

#if NETFRAMEWORK
      using HttpUtility = System.Net.WebUtility;
#endif

public static class EscapingUtils
{
    public static string EscapeJavaLike(string input) => EscapeCSharpRegular(input);
    public static string EscapeJavaScript(string input) => EscapeCSharpRegular(input);
    public static string EscapeCSharpRegular(string input)
    {
        var sb = new StringBuilder();
        foreach (var c in input)
        {
            sb.Append(c switch
            {
                '\"' => "\\\"",
                '\'' => "\\\'",
                '\\' => "\\\\",
                '\n' => "\\n",
                '\r' => "\\r",
                '\t' => "\\t",
                '\b' => "\\b",
                '\f' => "\\f",
                _ => c.ToString()
            });
        }
        return sb.ToString();
    }

    public static string UnescapeCStyle(string input) => Regex.Unescape(input);

    public static string EscapeJson(string input) => EscapeCSharpRegular(input);
    public static string UnescapeJson(string input)
    {
        using var doc = JsonDocument.Parse($"\"{input}\"");
        return doc.RootElement.GetString() ?? string.Empty;
    }

    public static string EscapeHtml(string input) => HttpUtility.HtmlEncode(input);
    public static string UnescapeHtml(string input) => HttpUtility.HtmlDecode(input);

    public static string EscapeXml(string input) => HttpUtility.HtmlEncode(input);
    public static string UnescapeXml(string input) => HttpUtility.HtmlDecode(input);

    public static string EscapeSql(string input) => input.Replace("'", "''");

    public static string EscapeCSharpVerbatim(string input) => input.Replace("\"", "\"\"");
    public static string UnescapeCSharpVerbatim(string input) => input.Replace("\"\"", "\"");
    public static string EscapeCSharpInterpolated(string input) => EscapeCSharpRegular(input).Replace("{", "{{").Replace("}", "}}");
    public static string UnescapeCSharpInterpolated(string input) => input.Replace("{{", "{").Replace("}}", "}").Replace("\\\"", "\"");
    public static string EscapeCSharpRaw(string input)
    {
        var maxQuotesInARow = 0;
        var currentRun = 0;
        foreach (var ch in input)
        {
            if (ch == '"')
            {
                currentRun++;
                if (currentRun > maxQuotesInARow)
                {
                    maxQuotesInARow = currentRun;
                }
            }
            else
            {
                currentRun = 0;
            }
        }

        var delimiterCount = Math.Max(3, maxQuotesInARow + 1);
        var delimiter = new string('"', delimiterCount);
        var hasNewLine = input.Contains('\n') || input.Contains('\r');
        return hasNewLine
            ? $"{delimiter}{Environment.NewLine}{input}{Environment.NewLine}{delimiter}"
            : $"{delimiter}{input}{delimiter}";
    }
    public static string EscapePhp(string input) => input.Replace("\"", "\\\"").Replace("$", "\\$");
    public static string UnescapePhp(string input) => input.Replace("\\\"", "\"").Replace("\\$", "$");
}
