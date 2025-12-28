namespace StringManipulation.Core;

/// <summary>
/// Settings that influence how camel/snake transitions are detected.
/// </summary>
public sealed class CaseSwitchingSettings
{
    /// <summary>
    /// If true, a separator is injected when a digit is followed by a letter (foo1Bar -> foo1_Bar).
    /// </summary>
    public bool SeparatorAfterDigit { get; set; } = true;

    /// <summary>
    /// If true, a separator is injected when a letter is followed by a digit (fooBar1 -> fooBar_1).
    /// </summary>
    public bool SeparatorBeforeDigit { get; set; } = true;

    /// <summary>
    /// If true, consecutive uppercase letters are split (XMLHttp -> XML_Http).
    /// </summary>
    public bool PutSeparatorBetweenUpperCases { get; set; } = true;
}
