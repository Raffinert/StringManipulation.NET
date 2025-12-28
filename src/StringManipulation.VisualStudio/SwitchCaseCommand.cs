using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Editor;
using Microsoft.VisualStudio.Extensibility.Shell;
using Microsoft.VisualStudio.RpcContracts.Notifications;
using StringManipulation.Core;
using StringManipulation.VisualStudio.UI;
using StyleType = StringManipulation.Core.Style;

namespace StringManipulation.VisualStudio;

[VisualStudioContribution]
internal class SwitchCaseCommand(VisualStudioExtensibility extensibility) : Command
{
    private readonly EditorExtensibility _editor = extensibility.Editor();
    private readonly ShellExtensibility _shell = extensibility.Shell();

    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.SwitchCase.DisplayName%");

    public override async Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken)
    {
        var style = await PromptForStyleAsync(cancellationToken);
        if (style is null)
        {
            return;
        }

        await EditorUtilities.ApplyToSelectionsAsync(
            _editor,
            context,
            cancellationToken,
            (_, text) => style.Value.Transform(text));
    }

    private async Task<StyleType?> PromptForStyleAsync(CancellationToken cancellationToken)
    {
        #pragma warning disable CA2000 // VS host owns the remote control lifecycle
        var dialog = new SwitchCaseDialog();
        #pragma warning restore CA2000

        var result = await _shell.ShowDialogAsync(
            dialog,
            "Switch Case",
            DialogOption.OKCancel,
            cancellationToken);

        return result == DialogResult.OK
            ? dialog.SelectedStyle
            : null;
    }
}
