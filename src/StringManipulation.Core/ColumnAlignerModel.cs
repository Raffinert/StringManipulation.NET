namespace StringManipulation.Core;

public class ColumnAlignerModel
{
    public enum Align
    {
        Values,
        Separators
    }

    public List<string> Separators { get; set; } = new();
    public bool SpaceBeforeSeparator { get; set; } = true;
    public bool SpaceAfterSeparator { get; set; } = true;
    public bool TrimValues { get; set; } = true;
    public bool RightAlignNumbers { get; set; }
    public bool RightAlignAll { get; set; }
    public bool TrimLines { get; set; }
    public Align AlignBy { get; set; } = Align.Separators;
    public bool SequentialProcessing { get; set; }
    public SortSettings SortSettings { get; set; } = new();
    public string? ColumnSortOrder { get; set; }
    public bool SkipFirstRow { get; set; }
    public bool SortOnly { get; set; }
    public string? MaxSeparatorsPerLine { get; set; }
    public string DecimalPlaceSeparator { get; set; } = ".";
    public string? AlignRightColumnIndexes { get; set; }
    public bool AlignDecimalSeparator { get; set; }
    public bool KeepLeadingIndent { get; set; } = true;
    public bool SbcCaseWorkaround { get; set; }

    public ColumnAlignerModel()
    {
    }

    public ColumnAlignerModel(params string[] separators)
    {
        Separators = separators.ToList();
    }

    public int MaxSeparatorsPerLineAsInt()
    {
        if (int.TryParse(MaxSeparatorsPerLine, out var value))
        {
            return value;
        }
        return int.MaxValue;
    }

    public List<int> ValidColumnSortOrder()
    {
        if (string.IsNullOrWhiteSpace(ColumnSortOrder))
        {
            return new List<int>();
        }

        var items = ColumnSortOrder!.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        var result = new List<int>();
        for (int i = items.Length - 1; i >= 0; i--)
        {
            var item = items[i];
            if (int.TryParse(item, out var index) && index > 0)
            {
                result.Add(index);
            }
            else
            {
                throw new SortException($"Invalid sort settings: '{item}'");
            }
        }
        return result;
    }
}
