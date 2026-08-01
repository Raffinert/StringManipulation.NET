using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Editor;
using Microsoft.VisualStudio.Extensibility.Shell;
using Microsoft.VisualStudio.RpcContracts.Notifications;
using StringManipulation.Core;
using StringManipulation.VisualStudio.UI;

namespace StringManipulation.VisualStudio;

[VisualStudioContribution]
internal class EncodeDecodeCommand(VisualStudioExtensibility extensibility) : Command
{
    private readonly EditorExtensibility _editor = extensibility.Editor();
    private readonly ShellExtensibility _shell = extensibility.Shell();

    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.EncodeDecode.DisplayName%");

    public override async Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken)
    {
        var state = DialogStateStore.Instance.Load();
        #pragma warning disable CA2000 // VS host owns the remote control lifecycle
        var dialog = new EncodeDecodeDialog(state.EncodeDecodeAction, state.EncodeDecodeMode);
        #pragma warning restore CA2000

        var result = await _shell.ShowDialogAsync(
            dialog,
            "Encode / Decode / Timestamp",
            DialogOption.OKCancel,
            cancellationToken);

        if (result != DialogResult.OK)
        {
            return;
        }

        var action = dialog.SelectedAction;
        var mode = dialog.SelectedMode;

        await EditorUtilities.ApplyToSelectionsAsync(
            _editor,
            context,
            cancellationToken,
            (_, text) => EncodeDecodeTransform.Transform(action, mode, text));

        DialogStateStore.Instance.Update(current =>
        {
            current.EncodeDecodeAction = action;
            current.EncodeDecodeMode = mode;
        });
        DialogStateStore.Instance.AddRecent(new RecentCommand
        {
            Kind = RecentCommandKind.EncodeDecode,
            Primary = action,
            Mode = mode
        });
    }
}
