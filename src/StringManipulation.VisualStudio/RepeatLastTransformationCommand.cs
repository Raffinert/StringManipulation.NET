using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Editor;

namespace StringManipulation.VisualStudio;

[VisualStudioContribution]
internal sealed class RepeatRecentTransformation1Command(VisualStudioExtensibility extensibility)
    : RepeatRecentTransformationCommandBase(extensibility, slotIndex: 0)
{
    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.RecentTransformation1.DisplayName%")
    {
        Shortcuts = [new CommandShortcutConfiguration(ModifierKey.ControlShiftLeftAlt, Key.VK_F1)]
    };
}

[VisualStudioContribution]
internal sealed class RepeatRecentTransformation2Command(VisualStudioExtensibility extensibility)
    : RepeatRecentTransformationCommandBase(extensibility, slotIndex: 1)
{
    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.RecentTransformation2.DisplayName%")
    {
        Shortcuts = [new CommandShortcutConfiguration(ModifierKey.ControlShiftLeftAlt, Key.VK_F2)]
    };
}

[VisualStudioContribution]
internal sealed class RepeatRecentTransformation3Command(VisualStudioExtensibility extensibility)
    : RepeatRecentTransformationCommandBase(extensibility, slotIndex: 2)
{
    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.RecentTransformation3.DisplayName%")
    {
        Shortcuts = [new CommandShortcutConfiguration(ModifierKey.ControlShiftLeftAlt, Key.VK_F3)]
    };
}

/// <summary>
/// A menu slot that repeats one entry of the recent-manipulation history. The slot keeps its
/// title and enabled state in sync with the history, so the menu always shows what will run.
/// </summary>
internal abstract class RepeatRecentTransformationCommandBase : Command
{
    private readonly EditorExtensibility _editor;
    private readonly int _slotIndex;

    protected RepeatRecentTransformationCommandBase(VisualStudioExtensibility extensibility, int slotIndex)
        : base(extensibility)
    {
        _editor = extensibility.Editor();
        _slotIndex = slotIndex;
        DialogStateStore.Instance.RecentCommandsChanged += OnRecentCommandsChanged;
        Refresh();
    }

    public override async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await base.InitializeAsync(cancellationToken);
        Refresh();
    }

    public override async Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken)
    {
        var command = DialogStateStore.Instance.Load().RecentCommands?.ElementAtOrDefault(_slotIndex);
        if (command is null)
        {
            Refresh();
            return;
        }

        await EditorUtilities.ApplyToSelectionsAsync(
            _editor,
            context,
            cancellationToken,
            (_, text) => RecentCommandExecutor.Apply(command, text));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            DialogStateStore.Instance.RecentCommandsChanged -= OnRecentCommandsChanged;
        }

        base.Dispose(disposing);
    }

    private void OnRecentCommandsChanged(object? sender, EventArgs e) => Refresh();

    private void Refresh()
    {
        var recent = DialogStateStore.Instance.Load().RecentCommands?.ElementAtOrDefault(_slotIndex);
        DisplayName = recent?.Display ?? "...";
        TooltipText = recent?.Display ?? "No saved manipulation in this slot.";
        SetEnabledState(recent is not null);
    }
}
