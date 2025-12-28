using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Editor;
using Microsoft.VisualStudio.Extensibility.Shell;
using Microsoft.VisualStudio.RpcContracts.Notifications;
using StringManipulation.Core;
using StringManipulation.VisualStudio.UI;

namespace StringManipulation.VisualStudio;

[VisualStudioContribution]
internal class MultiReplaceCommand(VisualStudioExtensibility extensibility) : Command
{
    private readonly EditorExtensibility _editor = extensibility.Editor();
    private readonly ShellExtensibility _shell = extensibility.Shell();

    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.MultiReplace.DisplayName%");

    public override async Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken)
    {
        var dialog = new MultiReplaceDialog();
        var result = await _shell.ShowDialogAsync(dialog, "Multi Replace", DialogOption.OKCancel, cancellationToken);
        if (result != DialogResult.OK)
        {
            return;
        }

        var model = dialog.Model;
        await EditorUtilities.ApplyToSelectionsAsync(_editor, context, cancellationToken,
            (_, text) => MultiReplace.Apply(text, model));
    }
}
