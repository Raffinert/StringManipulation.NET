using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Editor;
using Microsoft.VisualStudio.Extensibility.Shell;
using Microsoft.VisualStudio.RpcContracts.Notifications;
using StringManipulation.VisualStudio.UI;

namespace StringManipulation.VisualStudio;

[VisualStudioContribution]
internal class RecentTransformationsCommand(VisualStudioExtensibility extensibility) : Command
{
    private readonly EditorExtensibility _editor = extensibility.Editor();
    private readonly ShellExtensibility _shell = extensibility.Shell();

    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.BrowseRecentTransformations.DisplayName%");

    public override async Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken)
    {
        var commands = DialogStateStore.Instance.Load().RecentCommands ?? [];
        if (commands.Count == 0)
        {
            return;
        }

        var dialog = new RecentCommandsDialog(commands);
        var result = await _shell.ShowDialogAsync(dialog, "Recent Manipulations", DialogOption.OKCancel, cancellationToken);
        var command = dialog.SelectedCommand;
        if (result != DialogResult.OK || command is null)
        {
            return;
        }

        await EditorUtilities.ApplyToSelectionsAsync(
            _editor,
            context,
            cancellationToken,
            (_, text) => RecentCommandExecutor.Apply(command, text));
        DialogStateStore.Instance.AddRecent(command);
    }
}
