using Microsoft.VisualStudio.Extensibility;

namespace StringManipulation.VisualStudio;

[VisualStudioContribution]
public class StringManipulationExtension : Extension
{
    public override ExtensionConfiguration ExtensionConfiguration => new()
    {
        // The recent-manipulation command titles are restored from local state during
        // command-set initialization. Load the command set when a text editor becomes
        // active so those titles are ready before its context menu is opened.
        LoadedWhen = ActivationConstraint.EditorContentType("text"),
        Metadata = new ExtensionMetadata(
            id: "StringManipulation.VisualStudio",
            version: new Version(1, 18, 0, 0),
            publisherName: "Yevhen Cherkes",
            displayName: "String Manipulation",
            description: "Provides actions for text manipulation. A dotnet port of https://github.com/krasa/StringManipulation")
    };
}
