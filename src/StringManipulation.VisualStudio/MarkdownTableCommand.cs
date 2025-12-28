using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Editor;
using Microsoft.VisualStudio.Extensibility.Shell;
using Microsoft.VisualStudio.RpcContracts.Notifications;
using StringManipulation.Core;
using StringManipulation.VisualStudio.UI;

namespace StringManipulation.VisualStudio;

[VisualStudioContribution]
internal class MarkdownTableCommand(VisualStudioExtensibility extensibility) : Command
{
    private readonly EditorExtensibility _editor = extensibility.Editor();
    private readonly ShellExtensibility _shell = extensibility.Shell();

    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.MarkdownTable.DisplayName%");

    public override async Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken)
    {
        var dialog = new MarkdownTableDialog();
        var result = await _shell.ShowDialogAsync(dialog, "Markdown Table", DialogOption.OKCancel, cancellationToken);
        if (result != DialogResult.OK) return;

        await EditorUtilities.ApplyToSelectionsAsync(_editor, context, cancellationToken, (_, text) => BorderUtils.ToMarkdownTable(text, dialog.Delimiter));
    }
}
