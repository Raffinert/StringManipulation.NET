using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Shell;

namespace StringManipulation.VisualStudio;

internal static class EditorContextMenuContributions
{
    private static readonly Guid ShellMainMenuGuid = new("d309f791-903f-11d0-9efc-00a0c911004f");
    private const int EditorContextMenuId = 1037;

    [VisualStudioContribution]
    public static CommandGroupConfiguration EditorContextGroup => new(
        GroupPlacement.VsctParent(
            guid: ShellMainMenuGuid,
            id: EditorContextMenuId,
            priority: 0x0600))
    {
        Children =
        [
            GroupChild.Menu(EditorContextMenu)
        ]
    };

    [VisualStudioContribution]
    public static MenuConfiguration EditorContextMenu => new("%StringManipulation.EditorContextMenu.DisplayName%")
    {
        Children =
        [
            MenuChild.Group(GroupChild.Command<SwitchCaseCommand>(),
                GroupChild.Command<EncodeDecodeCommand>(),
                GroupChild.Command<MultiReplaceCommand>(),
                GroupChild.Command<ColumnAlignCommand>(),
                GroupChild.Command<MarkdownTableCommand>(),
                GroupChild.Command<HierarchicalSortCommand>(),
                GroupChild.Command<PasteCamelCaseCommand>(),
                GroupChild.Command<QuickTransformCommand>(),
                GroupChild.Menu(RecentTransformationsMenu))
        ]
    };

    [VisualStudioContribution]
    public static MenuConfiguration RecentTransformationsMenu => new("%StringManipulation.RecentTransformations.DisplayName%")
    {
        Children =
        [
            MenuChild.Group(
                GroupChild.Command<RepeatRecentTransformation1Command>(),
                GroupChild.Command<RepeatRecentTransformation2Command>(),
                GroupChild.Command<RepeatRecentTransformation3Command>(),
                GroupChild.Command<RecentTransformationsCommand>())
        ]
    };
}
