namespace StringManipulation.Core;

public static class PathUtils
{
    public static string ToWindowsSeparators(string input) => input.Replace('/', '\\');
    public static string ToUnixSeparators(string input) => input.Replace('\\', '/');
    public static string SwapSeparators(string input)
    {
        if (input.Contains('\\') && !input.Contains('/'))
        {
            return ToUnixSeparators(input);
        }
        if (input.Contains('/') && !input.Contains('\\'))
        {
            return ToWindowsSeparators(input);
        }
        return input.Replace('\\', '/').Replace('/', '\\');
    }
}
