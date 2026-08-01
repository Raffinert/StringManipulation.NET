using System;
using System.IO;
using System.Linq;
using Xunit;

namespace StringManipulation.Core.Tests;

public class BorderUtilsTests
{
    [Fact]
    public void ToMarkdownTable_BuildsHeaderAndSeparator()
    {
        var input = """
h1,h2
a,bb
longer,2
""";
        var result = BorderUtils.ToMarkdownTable(input, ',').ReplaceLineEndings("\n");
        var lines = result.Split('\n');

        Assert.Equal(4, lines.Length);
        Assert.StartsWith("| h1", lines[0]);
        Assert.Contains("h2 |", lines[0]);
        Assert.StartsWith("| ---", lines[1].Replace('-', '-'));
        Assert.EndsWith(" |", lines[1]);
        Assert.StartsWith("| a", lines[2]);
        Assert.StartsWith("| longer", lines[3]);
    }
}

public class CaseSwitchingSettingsTests
{
    [Fact]
    public void Defaults_AreEnabled()
    {
        var settings = new CaseSwitchingSettings();
        Assert.True(settings.SeparatorAfterDigit);
        Assert.True(settings.SeparatorBeforeDigit);
        Assert.True(settings.PutSeparatorBetweenUpperCases);
    }
}

public class StringUtilParityTests
{
    [Fact]
    public void RemoveAllSpace_StripsWhitespace()
    {
        var input = " a \t b \n c ";
        Assert.Equal("abc", StringUtil.RemoveAllSpace(input));
    }

    [Fact]
    public void TrimAllSpace_CollapsesWhitespace()
    {
        var input = " a \t  b  c ";
        Assert.Equal("a b c", StringUtil.TrimAllSpace(input));
    }

    [Fact]
    public void CamelToText_SplitsCamelAndDigits()
    {
        const string input = "fooBar1Baz";
        const string expected = "foo bar 1 baz";
        Assert.Equal(expected, StringUtil.CamelToText(input));
    }

    [Fact]
    public void CapitalizeFirstWord_OnlyFirstOccurrence()
    {
        const string input = "hello world";
        var result = StringUtil.CapitalizeFirstWord(input, new[] { ' ' });
        const string expected = "Hello world";
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ToSoftCamelCase_UsesWhitespaceAndUnderscore()
    {
        const string input = "foo bar_baz";
        const string expected = "FooBarBaz";
        Assert.Equal(expected, StringUtil.ToSoftCamelCase(input));
    }

    [Fact]
    public void WordsToConstantCase_AddsUnderscores()
    {
        const string input = "hello world";
        const string expected = "HELLO_WORLD";
        Assert.Equal(expected, StringUtil.WordsToConstantCase(input));
    }

    [Fact]
    public void ToDotCase_AddsSeparatorsBetweenWords()
    {
        const string input = "FooBar1Baz";
        const string expected = "foo.bar.1.baz";
        Assert.Equal(expected, StringUtil.ToDotCase(input));
    }

    [Fact]
    public void WordsToHyphenCase_ReplacesSeparators()
    {
        const string input = "Hello_world again";
        const string expected = "hello-world-again";
        Assert.Equal(expected, StringUtil.WordsToHyphenCase(input));
    }

    [Fact]
    public void IndexOfAnyButWhitespace_FindsFirstNonSpace()
    {
        Assert.Equal(3, StringUtil.IndexOfAnyButWhitespace("   a"));
        Assert.Equal(0, StringUtil.IndexOfAnyButWhitespace("abc"));
    }

    [Fact]
    public void SubstringUntilSpecialCharacter_TruncatesAtSymbol()
    {
        const string input = "  abc$def";
        Assert.Equal("  abc", StringUtil.SubstringUntilSpecialCharacter(input));
    }

    [Fact]
    public void ContainsOnlyLettersAndDigits_DetectsInvalidCharacters()
    {
        Assert.True(StringUtil.ContainsOnlyLettersAndDigits("abc123"));
        Assert.False(StringUtil.ContainsOnlyLettersAndDigits("abc-123"));
    }

    [Fact]
    public void SplitToTokensBySpace_PreservesWhitespaceTokens()
    {
        var tokens = StringUtil.SplitToTokensBySpace("a  b");
        Assert.Equal(new[] { "a", "  ", "b" }, tokens);
    }

    [Fact]
    public void ToSpringEnvVariable_StripsSeparatorsAndUppercases()
    {
        const string input = "spring.datasource.url";
        const string expected = "SPRING_DATASOURCE_URL";
        Assert.Equal(expected, StringUtil.ToSpringEnvVariable(input));
    }

    [Fact]
    public void RightAlignNumber_AlignsOnlyNumbers()
    {
        Assert.Equal("   42", StringUtil.RightAlignNumber("42", 5));
        Assert.Equal("text", StringUtil.RightAlignNumber("text", 5));
    }
}

public class ColumnAlignerPortTests
{
    [Fact]
    public void Align_RightAlignsNumbers()
    {
        var model = new ColumnAlignerModel(",")
        {
            AlignBy = ColumnAlignerModel.Align.Separators,
            TrimValues = true,
            TrimLines = true,
            SpaceAfterSeparator = true,
            SpaceBeforeSeparator = false,
            RightAlignNumbers = true,
            SequentialProcessing = false
        };
        var aligner = new ColumnAligner(model);
        var input = "x,2\ny,10";
        var result = aligner.Align(input).Replace("\r\n", "\n").TrimEnd();
        var expected = "x,  2\ny, 10";
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Align_RespectsSortOrder()
    {
        var model = new ColumnAlignerModel(",")
        {
            AlignBy = ColumnAlignerModel.Align.Separators,
            ColumnSortOrder = "1",
            SortSettings = new SortSettings { Descending = false }
        };
        var aligner = new ColumnAligner(model);
        var input = "b,2\na,1";
        var result = aligner.Align(input).Replace("\r\n", "\n").Split('\n');
        Assert.StartsWith("a", result[0]);
        Assert.StartsWith("b", result[1]);
    }
    
    [Fact]
    public void Align_MultipleSeparators()
    {
        var model = new ColumnAlignerModel(",")
        {
            AlignBy = ColumnAlignerModel.Align.Separators,
            Separators = ["//", "="]
        };
        var aligner = new ColumnAligner(model);
        var input = """
                    ShortName = 0,       // Short type name
                    NestedQualified = 1, // Include the enclosing class name for nested types, but not the namespace.
                    FullName = 2         // Full type name
                    """;
        var result = aligner.Align(input).ReplaceLineEndings();
        Assert.Equal("""
                     ShortName       = 0, // Short type name
                     NestedQualified = 1, // Include the enclosing class name for nested types, but not the namespace.
                     FullName        = 2  // Full type name
                     """.ReplaceLineEndings(), result);
    }
}

public class DiacriticsToAsciiTests
{
    [Fact]
    public void ToPlain_RemovesAccents()
    {
        const string input = "Crème brûléeøæ";
        var result = DiacriticsToAscii.ToPlain(input);
        const string expected = "Creme bruleeoa";
        Assert.Equal(expected, result);
    }
}

public class FilterUtilsTests
{
    [Fact]
    public void TrimLines_RemovesLeadingAndTrailing()
    {
        var input = "  a  \n b ";
        var result = FilterUtils.TrimLines(input, leading: true, trailing: true);
        var expected = "a\nb".ReplaceLineEndings(Environment.NewLine);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void CollapseWhitespace_NormalizesToSingleSpaces()
    {
        var input = "a   b\tc";
        var result = FilterUtils.CollapseWhitespace(input);
        const string expected = "a b c";
        Assert.Equal(expected, result);
    }

    [Fact]
    public void RemoveEmptyLines_CanCollapseConsecutiveOnly()
    {
        var input = "a\n\n\nb\n\nc";
        var collapsed = FilterUtils.RemoveEmptyLines(input, consecutiveOnly: true);
        var trimmed = FilterUtils.RemoveEmptyLines(input);
        Assert.Equal("a\n\nb\n\nc".ReplaceLineEndings(Environment.NewLine), collapsed);
        Assert.Equal("a\nb\nc".ReplaceLineEndings(Environment.NewLine), trimmed);
    }

    [Fact]
    public void RemoveDuplicates_And_KeepDuplicatesOnly()
    {
        var input = "a\na\nb\nc\nc";
        Assert.Equal("a\nb\nc".ReplaceLineEndings(Environment.NewLine), FilterUtils.RemoveDuplicates(input));
        Assert.Equal("a\na\nc\nc".ReplaceLineEndings(Environment.NewLine), FilterUtils.KeepDuplicatesOnly(input));
    }

    [Fact]
    public void Grep_FiltersAndInverts()
    {
        var input = "alpha\nbeta\ngamma";
        Assert.Equal("beta", FilterUtils.Grep(input, "beta"));
        Assert.Equal("alpha\ngamma".ReplaceLineEndings(Environment.NewLine), FilterUtils.Grep(input, "beta", invert: true));
    }
}

public class HierarchicalSortUtilsTests
{
    [Fact]
    public void SortsByHierarchy()
    {
        var input = """
a/b
b
a/a
""";
        var result = HierarchicalSortUtils.Sort(input);
        var expected = """
a/a
a/b
b
""".TrimEnd().ReplaceLineEndings(Environment.NewLine);
        Assert.Equal(expected, result);
    }
}

public class JsonYamlUtilsTests
{
    [Fact]
    public void MinifyJson_RemovesWhitespace()
    {
        var pretty = """
{
  "a": 1,
  "b": 2
}
""";
        var minified = JsonYamlUtils.MinifyJson(pretty);
        const string expected = """{"a":1,"b":2}""";
        Assert.Equal(expected, minified);
    }

    [Fact]
    public void PrettyJson_AddsIndentation()
    {
        const string json = """{"a":1,"b":2}""";
        var pretty = JsonYamlUtils.PrettyJson(json);
        var expected = """
{
  "a": 1,
  "b": 2
}
""".ReplaceLineEndings(Environment.NewLine);
        Assert.Equal(expected, pretty);
    }

    [Fact]
    public void PrettyYaml_NormalizesViaJsonRoundtrip()
    {
        var yaml = """
foo: bar
nums:
  - 1
  - 2
""";
        var pretty = JsonYamlUtils.PrettyYaml(yaml);
        var expected = ConversionUtils.JsonToYaml(ConversionUtils.YamlToJson(yaml));
        Assert.Equal(expected, pretty);
    }

    [Fact]
    public void MinifyYaml_ProducesPrettyJson()
    {
        var yaml = """
foo: bar
nums:
  - 1
  - 2
""";
        var json = JsonYamlUtils.MinifyYaml(yaml);
        var expected = """
{
  "foo": "bar",
  "nums": [
    "1",
    "2"
  ]
}
""".ReplaceLineEndings(Environment.NewLine);
        Assert.Equal(expected, json);
    }
}

public class MultiReplaceTests
{
    [Fact]
    public void Apply_RunsLiteralAndRegexRules()
    {
        var model = new MultiReplaceModel
        {
            Rules =
            {
                new ReplaceRule { Search = "cat", Replace = "dog" },
                new ReplaceRule { Search = "[0-9]+", Replace = "#", UseRegex = true }
            }
        };

        var input = "cat123";
        var result = MultiReplace.Apply(input, model);
        const string expected = "dog#";
        Assert.Equal(expected, result);
    }

    [Fact]
    public void SaveAndLoad_PreservesRules()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "MultiReplaceTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        var path = Path.Combine(tempDir, "rules.json");
        var originalCurrentDirectory = Directory.GetCurrentDirectory();
        var model = new MultiReplaceModel
        {
            Rules = { new ReplaceRule { Search = "a", Replace = "b" } }
        };

        try
        {
            Directory.SetCurrentDirectory(tempDir);
            MultiReplace.Save(Path.GetFileName(path), model);
            var loaded = MultiReplace.Load(path);

            Assert.Single(loaded.Rules);
            Assert.Equal("a", loaded.Rules[0].Search);
            Assert.Equal("b", loaded.Rules[0].Replace);
        }
        finally
        {
            Directory.SetCurrentDirectory(originalCurrentDirectory);
            Directory.Delete(tempDir, recursive: true);
        }
    }
}

public class PathUtilsTests
{
    [Fact]
    public void ToWindowsSeparators_ReplacesForwardSlashes()
    {
        const string input = "a/b/c";
        const string expected = @"a\b\c";
        Assert.Equal(expected, PathUtils.ToWindowsSeparators(input));
    }

    [Fact]
    public void ToUnixSeparators_ReplacesBackslashes()
    {
        const string input = @"a\b\c";
        const string expected = "a/b/c";
        Assert.Equal(expected, PathUtils.ToUnixSeparators(input));
    }

    [Fact]
    public void SwapSeparators_DetectsDirection()
    {
        const string windows = @"a\b\c";
        const string unix = "a/b/c";
        Assert.Equal(unix, PathUtils.SwapSeparators(windows));
        Assert.Equal(windows, PathUtils.SwapSeparators(unix));
    }
}

public class PluginStateTests
{
    [Fact]
    public void Singleton_Instance_And_Defaults()
    {
        var first = PluginState.Instance;
        var second = PluginState.Instance;
        Assert.Same(first, second);
        Assert.False(first.NormalizeCaseSwitching);
        Assert.True(first.CaseSwitchingSettings.SeparatorAfterDigit);
    }
}

public class QuoteUtilsTests
{
    [Fact]
    public void SwapQuotes_ReplacesSpecifiedQuote()
    {
        const string input = "'a'\"b\"";
        var result = QuoteUtils.SwapQuotes(input, '\'', '"');
        const string expected = "\"a\"\"b\"";
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ShiftQuotes_CyclesThroughStyles()
    {
        const string input = "\"'`";
        var result = QuoteUtils.ShiftQuotes(input);
        const string expected = "'`\"";
        Assert.Equal(expected, result);
    }
}

public class SortingUtilsTests
{
    [Fact]
    public void SortLines_RespectsComparison()
    {
        var input = """
Bravo
alpha
Charlie
""";
        var asc = SortingUtils.SortLines(input, StringComparison.OrdinalIgnoreCase);
        var desc = SortingUtils.SortLines(input, StringComparison.OrdinalIgnoreCase, descending: true);
        var expectedAsc = """
alpha
Bravo
Charlie
""".TrimEnd().ReplaceLineEndings(Environment.NewLine);
        var expectedDesc = """
Charlie
Bravo
alpha
""".TrimEnd().ReplaceLineEndings(Environment.NewLine);
        Assert.Equal(expectedAsc, asc);
        Assert.Equal(expectedDesc, desc);
    }

    [Fact]
    public void SortByLength_SortsShortToLong()
    {
        var input = """
ccc
a
bb
""";
        var asc = SortingUtils.SortByLength(input);
        var desc = SortingUtils.SortByLength(input, descending: true);
        Assert.Equal("a\nbb\nccc", asc.Replace("\r\n", "\n"));
        Assert.Equal("ccc\nbb\na", desc.Replace("\r\n", "\n"));
    }

    [Fact]
    public void ReverseLines_FlipsOrder()
    {
        var input = "a\nb\nc";
        var result = SortingUtils.ReverseLines(input);
        Assert.Equal("c\nb\na", result.Replace("\r\n", "\n"));
    }

    [Fact]
    public void ShuffleLines_KeepsAllElements()
    {
        var input = "a\nb\nc";
        var result = SortingUtils.ShuffleLines(input);
        var originalSet = input.Replace("\r\n", "\n").Split('\n').OrderBy(x => x);
        var shuffledSet = result.Replace("\r\n", "\n").Split('\n').OrderBy(x => x);
        Assert.Equal(originalSet, shuffledSet);
    }
}

public class WordUtilsTests
{
    [Fact]
    public void CapitalizeFully_HandlesDelimiter()
    {
        const string input = "hello-world";
        var result = WordUtils.CapitalizeFully(input, '-');
        const string expected = "Hello-World";
        Assert.Equal(expected, result);
    }

    [Fact]
    public void CapitalizeFirst_OnlyFirstWord()
    {
        const string input = "hello world";
        var result = WordUtils.CapitalizeFirst(input, WordUtils.Delimiters);
        const string expected = "Hello world";
        Assert.Equal(expected, result);
    }
}
