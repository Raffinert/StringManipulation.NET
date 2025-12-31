using Microsoft.VisualStudio.Extensibility;

namespace StringManipulation.VisualStudio;

[VisualStudioContribution]
public class StringManipulationExtension : Extension
{
    public override ExtensionConfiguration ExtensionConfiguration => new()
    {
        Metadata = new ExtensionMetadata(
            id: "StringManipulation.VisualStudio",
            version: new Version(1, 0, 0, 0),
            publisherName: "Yevhen Cherkes",
            displayName: "String Manipulation",
            description: "Provides actions for text manipulation. A dotnet port of https://github.com/krasa/StringManipulation")
    };
}
