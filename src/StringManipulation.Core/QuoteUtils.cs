namespace StringManipulation.Core;

public static class QuoteUtils
{
    public static string SwapQuotes(string input, char fromQuote, char toQuote)
    {
        var chars = input.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (chars[i] == fromQuote)
            {
                chars[i] = toQuote;
            }
        }
        return new string(chars);
    }

    public static string ShiftQuotes(string input)
    {
        // cycle between " -> ' -> `
        char Next(char c) => c switch
        {
            '"' => '\'',
            '\'' => '`',
            '`' => '"',
            _ => c
        };
        var chars = input.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            chars[i] = Next(chars[i]);
        }
        return new string(chars);
    }
}
