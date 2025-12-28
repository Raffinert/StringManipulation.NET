using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Editor;
using Microsoft.VisualStudio.Extensibility.Shell;
using Microsoft.VisualStudio.RpcContracts.Notifications;
using StringManipulation.Core;
using StringManipulation.VisualStudio.UI;

namespace StringManipulation.VisualStudio;

[VisualStudioContribution]
internal class ColumnAlignCommand(VisualStudioExtensibility extensibility) : Command
{
    private readonly EditorExtensibility _editor = extensibility.Editor();
    private readonly ShellExtensibility _shell = extensibility.Shell();

    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.AlignColumns.DisplayName%");

    public override async Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken)
    {
        #pragma warning disable CA2000 // VS host owns remote control
        var dialog = new ColumnAlignDialog();
        #pragma warning restore CA2000

        var result = await _shell.ShowDialogAsync(
            dialog,
            "Align Columns",
            DialogOption.OKCancel,
            cancellationToken);

        if (result != DialogResult.OK)
        {
            return;
        }

        var model = dialog.BuildModel();
        var aligner = new ColumnAligner(model);

        await EditorUtilities.ApplyToSelectionsAsync(_editor, context, cancellationToken, (_, text) =>
        {
            var aligned = aligner.Align(text.Replace("\r\n", "\n"));
            return aligned;
        });
    }
}
