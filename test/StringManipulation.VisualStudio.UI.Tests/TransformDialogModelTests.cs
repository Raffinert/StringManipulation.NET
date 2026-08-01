using StringManipulation.Core;
using StringManipulation.VisualStudio.UI;
using Xunit;

namespace StringManipulation.VisualStudio.UI.Tests;

public class TransformDialogModelTests
{
    public static TheoryData<TransformOperation, string> DefaultModes => new()
    {
        { TransformOperation.Escape, "java" },
        { TransformOperation.Unescape, "java" },
        { TransformOperation.Sort, "asc" },
        { TransformOperation.Filter, "trim" },
        { TransformOperation.Increment, "delta" },
        { TransformOperation.Quote, "swap-double-single" },
        { TransformOperation.PathSeparators, "win" },
        { TransformOperation.Convert, "json-to-yaml" },
        { TransformOperation.Json, "pretty" },
        { TransformOperation.Yaml, "pretty" },
        { TransformOperation.Align, "delimiter" }
    };

    [Theory]
    [MemberData(nameof(DefaultModes))]
    public void SelectedOperation_PopulatesAndSelectsItsDefaultMode(TransformOperation operation, string expectedMode)
    {
        var model = new TransformDialogModel(operation);

        Assert.Equal(expectedMode, model.SelectedMode);
        Assert.Contains(expectedMode, model.Modes);
    }

    [Fact]
    public void RestoredMode_IsKeptWhenItIsValidForTheOperation()
    {
        var model = new TransformDialogModel(TransformOperation.Escape, "json");

        Assert.Equal("json", model.SelectedMode);
    }

    [Fact]
    public void InvalidRestoredMode_FallsBackToTheOperationDefault()
    {
        var model = new TransformDialogModel(TransformOperation.Sort, "json");

        Assert.Equal("asc", model.SelectedMode);
    }
}
