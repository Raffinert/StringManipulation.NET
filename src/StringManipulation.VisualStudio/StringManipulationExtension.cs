using Microsoft.VisualStudio.Extensibility;

namespace StringManipulation.VisualStudio;

[VisualStudioContribution]
public class StringManipulationExtension : Extension
{
    public override ExtensionConfiguration ExtensionConfiguration => new()
    {
        // Out-of-process extensions otherwise load on first command execution, so the
        // recent-manipulation slots would show their placeholder titles until then.
        // Load when a text editor becomes active so the slots show the saved history.
        // (This is also the command set's supported scope: commands are hidden outside
        // text editors, which is fine because they all live in the editor context menu.)
        LoadedWhen = ActivationConstraint.EditorContentType("text"),
        Metadata = new ExtensionMetadata(
            id: "StringManipulation.VisualStudio",
            version: new Version(1, 1, 2, 0),
            publisherName: "Yevhen Cherkes",
            displayName: "String Manipulation",
            description: "Provides actions for text manipulation. A dotnet port of https://github.com/krasa/StringManipulation")
        {
            Icon = "Images/icon.png",
            PreviewImage = "Images/preview.png",
        },
    };
}
