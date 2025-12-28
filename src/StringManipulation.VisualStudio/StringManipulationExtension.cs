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
            publisherName: "StringManipulation",
            displayName: "String Manipulation",
            description: "String manipulation commands powered by StringManipulation.Core."),
        //RequiresInProcessHosting = true
    };
}
