using System.Windows;
using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Editor;
using StringManipulation.Core;
using StyleType = StringManipulation.Core.Style;

namespace StringManipulation.VisualStudio;

[VisualStudioContribution]
internal class PasteCamelCaseCommand(VisualStudioExtensibility extensibility) : Command
{
    private readonly EditorExtensibility _editor = extensibility.Editor();

    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.PasteCamelCase.DisplayName%");

    public override async Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken)
    {
        var clipboardText = await GetClipboardTextAsync(cancellationToken);
        if (string.IsNullOrEmpty(clipboardText))
        {
            return;
        }

        var transformed = StyleType.CamelCase.Transform(clipboardText);
        var textView = await _editor.GetActiveTextViewAsync(context, cancellationToken);
        if (textView == null)
        {
            return;
        }

        await _editor.EditAsync(editBatch =>
        {
            var docEditor = textView.Document.AsEditable(editBatch);
            var selection = textView.Selection;
            var range = selection.IsEmpty
                ? new TextRange(textView.Document, selection.ActivePosition.Offset, 0)
                : selection.Extent;
            docEditor.Replace(range, transformed);
        }, cancellationToken);
    }

    private static Task<string?> GetClipboardTextAsync(CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<string?>();

        var thread = new Thread(() =>
        {
            try
            {
                tcs.TrySetResult(Clipboard.ContainsText() ? Clipboard.GetText() : string.Empty);
            }
            catch (Exception ex)
            {
                tcs.TrySetException(ex);
            }
        })
        {
            IsBackground = true,
            Name = "PasteCamelCaseClipboard"
        };

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        cancellationToken.Register(() => tcs.TrySetCanceled(cancellationToken));
        return tcs.Task;
    }
}
