# StringManipulation.Net

Port of the IntelliJ String Manipulation plugin to .NET with three deliverables:

- `StringManipulation.Core`: shared library that implements case switching and other text utilities.
- `StringManipulation.VisualStudio`: VSIX extension exposing the tools in Visual Studio (context menu command).
- `StringManipulation.Cli`: CLI that exposes the same transformations for editor integrations (VS Code / Notepad++ can shell out).

## Building
```bash
cd dotnet
dotnet build
```

## Using the CLI
```bash
echo "foo_bar" | dotnet run --project src/StringManipulation.Cli -- switch CamelCase
echo "FooBar"  | dotnet run --project src/StringManipulation.Cli -- switch snakecase
```

## Visual Studio extension
- Build `StringManipulation.VisualStudio` to produce a VSIX.
- Install the VSIX in VS 2022+. Right-click in the editor and choose `String Manipulation - Switch Case...`, pick a target style, and the selection (or whole document) is rewritten.

## Integrating with VS Code / Notepad++
- VS Code: wrap the CLI in a simple `command` that pipes selections to the CLI and replaces with stdout.
- Notepad++: use NppExec or a PythonScript macro to call the CLI with the selected text.
