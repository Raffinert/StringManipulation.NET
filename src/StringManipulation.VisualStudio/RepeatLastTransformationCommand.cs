using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Editor;
using StringManipulation.Core;

namespace StringManipulation.VisualStudio;

[VisualStudioContribution]
internal sealed class RepeatRecentTransformation1Command : Command
{
    private readonly EditorExtensibility _editor;

    public RepeatRecentTransformation1Command(VisualStudioExtensibility extensibility)
        : base(extensibility)
    {
        _editor = extensibility.Editor();
        RecentTransformationRunner.InitializeSlot(this, 0);
    }

    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.RecentTransformation1.DisplayName%")
    {
        Shortcuts = [new CommandShortcutConfiguration(ModifierKey.ControlLeftAlt, Key.VK_NUMPAD1)]
    };

    public override async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await base.InitializeAsync(cancellationToken);
        RecentTransformationRunner.InitializeSlot(this, 0);
    }

    public override Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken) =>
        RecentTransformationRunner.RunAsync(_editor, 0, context, cancellationToken);
}

[VisualStudioContribution]
internal sealed class RepeatRecentTransformation2Command : Command
{
    private readonly EditorExtensibility _editor;

    public RepeatRecentTransformation2Command(VisualStudioExtensibility extensibility)
        : base(extensibility)
    {
        _editor = extensibility.Editor();
        RecentTransformationRunner.InitializeSlot(this, 1);
    }

    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.RecentTransformation2.DisplayName%")
    {
        Shortcuts = [new CommandShortcutConfiguration(ModifierKey.ControlLeftAlt, Key.VK_NUMPAD2)]
    };

    public override async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await base.InitializeAsync(cancellationToken);
        RecentTransformationRunner.InitializeSlot(this, 1);
    }

    public override Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken) =>
        RecentTransformationRunner.RunAsync(_editor, 1, context, cancellationToken);
}

[VisualStudioContribution]
internal sealed class RepeatRecentTransformation3Command : Command
{
    private readonly EditorExtensibility _editor;

    public RepeatRecentTransformation3Command(VisualStudioExtensibility extensibility)
        : base(extensibility)
    {
        _editor = extensibility.Editor();
        RecentTransformationRunner.InitializeSlot(this, 2);
    }

    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.RecentTransformation3.DisplayName%")
    {
        Shortcuts = [new CommandShortcutConfiguration(ModifierKey.ControlLeftAlt, Key.VK_NUMPAD3)]
    };

    public override async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await base.InitializeAsync(cancellationToken);
        RecentTransformationRunner.InitializeSlot(this, 2);
    }

    public override Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken) =>
        RecentTransformationRunner.RunAsync(_editor, 2, context, cancellationToken);
}

internal static class RecentTransformationRunner
{
    public static void InitializeSlot(Command command, int slotIndex)
    {
        var recent = DialogStateStore.Instance.Load().RecentCommands?.ElementAtOrDefault(slotIndex);
        command.DisplayName = recent?.Display ?? "...";
        command.TooltipText = recent?.Display ?? "No saved manipulation in this slot.";
        command.SetEnabledState(recent is not null);
    }

    public static async Task RunAsync(
        EditorExtensibility editor,
        int slotIndex,
        IClientContext context,
        CancellationToken cancellationToken)
    {
        var command = DialogStateStore.Instance.Load().RecentCommands?.ElementAtOrDefault(slotIndex);
        if (command is null)
        {
            return;
        }

        await EditorUtilities.ApplyToSelectionsAsync(
            editor,
            context,
            cancellationToken,
            (_, text) => RecentCommandExecutor.Apply(command, text));
    }
}
