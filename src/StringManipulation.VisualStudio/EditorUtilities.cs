using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Editor;

namespace StringManipulation.VisualStudio;

internal static class EditorUtilities
{
    //public static async Task ApplyToSelectionsAsync(
    //    EditorExtensibility editor,
    //    IClientContext context,
    //    CancellationToken cancellationToken,
    //    Func<TextRange, string, Task<string>> transform)
    //{
    //    var textView = await editor.GetActiveTextViewAsync(context, cancellationToken);
    //    if (textView == null)
    //    {
    //        return;
    //    }
        

    //    var selections = textView.Selections?.Count > 0
    //        ? textView.Selections
    //        : [textView.Selection];

    //    var ranges = new List<TextRange>();
    //    var replacements = new List<string>();

    //    foreach (var selection in selections)
    //    {
    //        var range = selection.IsEmpty
    //            ? textView.Document.GetLineFromPosition(selection.ActivePosition.Offset).TextIncludingLineBreak
    //            : selection.Extent;

    //        var original = range.CopyToString();
    //        var updated = await transform(range, original ?? string.Empty);
    //        ranges.Add(range);
    //        replacements.Add(updated);
    //    }

    //    await editor.EditAsync(editBatch =>
    //    {
    //        var docEditor = textView.Document.AsEditable(editBatch);
    //        for (var i = 0; i < ranges.Count; i++)
    //        {
    //            docEditor.Replace(ranges[i], replacements[i]);
    //        }
    //    }, cancellationToken);
    //}

    public static async Task ApplyToSelectionsAsync(
        EditorExtensibility editor,
        IClientContext context,
        CancellationToken cancellationToken,
        Func<TextRange, string, string> transform)
    {
        var textView = await editor.GetActiveTextViewAsync(context, cancellationToken);
        if (textView == null)
        {
            return;
        }


        var selections = textView.Selections?.Count > 0
            ? textView.Selections
            : [textView.Selection];

        var ranges = new List<TextRange>();
        var replacements = new List<string>();

        foreach (var selection in selections)
        {
            var range = selection.IsEmpty
                ? textView.Document.GetLineFromPosition(selection.ActivePosition.Offset).TextIncludingLineBreak
                : selection.Extent;

            var original = range.CopyToString();
            var updated = transform(range, original ?? string.Empty);
            ranges.Add(range);
            replacements.Add(updated);
        }

        await editor.EditAsync(editBatch =>
        {
            var docEditor = textView.Document.AsEditable(editBatch);
            for (var i = 0; i < ranges.Count; i++)
            {
                docEditor.Replace(ranges[i], replacements[i]);
            }
        }, cancellationToken);
    }
}
