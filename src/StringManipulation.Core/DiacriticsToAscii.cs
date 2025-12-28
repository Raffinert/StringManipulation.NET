using System.Text;

namespace StringManipulation.Core;

public static class DiacriticsToAscii
{
    private static readonly Encoding LatinizeEncoding;

    static DiacriticsToAscii()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        LatinizeEncoding = Encoding.GetEncoding("ISO-8859-8");
    }
    
    public static string ToPlain(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        input = input.Replace("ß", "ss");

        var strBytes = LatinizeEncoding.GetBytes(input);

        return LatinizeEncoding.GetString(strBytes);
    }
}
