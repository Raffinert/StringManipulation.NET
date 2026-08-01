using StringManipulation.Core;

namespace StringManipulation.VisualStudio;

internal static class RecentCommandExecutor
{
    public static string Apply(RecentCommand command, string text) => command.Kind switch
    {
        RecentCommandKind.SwitchCase when Enum.TryParse<Style>(command.Primary, out var style) => style.Transform(text),
        RecentCommandKind.EncodeDecode => EncodeDecodeTransform.Transform(command.Primary, command.Mode, text),
        RecentCommandKind.QuickTransform when Enum.TryParse<TransformOperation>(command.Primary, out var operation) =>
            QuickTransform.Transform(text, operation, command.Mode, command.Parameter),
        _ => text
    };
}
