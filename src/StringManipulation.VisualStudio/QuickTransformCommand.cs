using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Editor;
using Microsoft.VisualStudio.Extensibility.Shell;
using Microsoft.VisualStudio.RpcContracts.Notifications;
using StringManipulation.Core;
using StringManipulation.VisualStudio.UI;

namespace StringManipulation.VisualStudio;

[VisualStudioContribution]
internal class QuickTransformCommand(VisualStudioExtensibility extensibility) : Command
{
    private readonly EditorExtensibility _editor = extensibility.Editor();
    private readonly ShellExtensibility _shell = extensibility.Shell();

    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.QuickTransform.DisplayName%");

    public override async Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken)
    {
        var state = DialogStateStore.Instance.Load();
        var operation = Enum.TryParse<TransformOperation>(state.TransformOperation, out var savedOperation)
            ? savedOperation
            : (TransformOperation?)null;
        var dialog = new TransformDialog(operation, state.TransformMode, state.TransformParameter);
        var result = await _shell.ShowDialogAsync(dialog, "More Manipulations", DialogOption.OKCancel, cancellationToken);
        if (result != DialogResult.OK) return;

        await EditorUtilities.ApplyToSelectionsAsync(_editor, context, cancellationToken, (_, text) => QuickTransform.Transform(text, dialog.SelectedOperation, dialog.SelectedMode, dialog.Parameter));

        DialogStateStore.Instance.Update(current =>
        {
            current.TransformOperation = dialog.SelectedOperation.ToString();
            current.TransformMode = dialog.SelectedMode;
            current.TransformParameter = dialog.Parameter;
        });
        DialogStateStore.Instance.AddRecent(new RecentCommand
        {
            Kind = RecentCommandKind.QuickTransform,
            Primary = dialog.SelectedOperation.ToString(),
            Mode = dialog.SelectedMode,
            Parameter = dialog.Parameter
        });
    }
}
