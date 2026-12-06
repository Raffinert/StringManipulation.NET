[![Stand With Ukraine](https://github.com/user-attachments/assets/f9a7bb0c-5cec-45da-93d8-8eb9f17c51e7)](https://stand-with-ukraine.pp.ua)

<img src="https://github.com/Raffinert/StringManipulation.NET/blob/main/src/StringManipulation.VisualStudio/Images/icon.png?raw=true" alt="String Manipulation icon" width="96" height="96">

# [String Manipulation for Visual Studio](https://marketplace.visualstudio.com/items?itemName=YevhenCherkes.StringManipulation)

Fast, practical text transformations directly in the Visual Studio editor. This Visual Studio 2022+ extension is a .NET port of the IntelliJ String Manipulation plugin.

Select text and open the editor context menu, then choose **String Manipulation**. If nothing is selected, commands operate on the current line.

![String Manipulation demo: Switch Case, Encode/Decode, Align Columns, Markdown Table, JSON pretty print, and Recent Manipulations in the Visual Studio editor](https://github.com/Raffinert/StringManipulation.NET/blob/main/docs/string-manipulation-demo.gif?raw=true)

## Features

### Everyday editing

- **Switch Case** — convert text to camelCase, PascalCase, snake_case, kebab-case, dot.case, sentence case, UPPER CASE, and more.
- **Encode/Decode** — Base64, hexadecimal, URL, Unicode, hashes, and Unix timestamp conversion.
- **Multi Replace** — run a saved collection of replacements.
- **Align Columns** — align delimited values into readable columns.
- **Markdown Table** — format delimited text as a Markdown table.
- **Hierarchical Sort** — sort nested or hierarchical text.
- **Paste camelCase** — paste clipboard text as camelCase.

### More Manipulations

The **More Manipulations...** dialog includes:

- Escape and unescape text for C#, JSON, JavaScript, HTML, XML, PHP, and SQL.
- Sort, reverse, shuffle, or sort by length.
- Trim, filter, grep, remove empty lines, and remove duplicates.
- Increment numbers and adjust quotes or path separators.
- Convert JSON and YAML, or pretty-print and minify either format.
- Align values by a custom delimiter.

### Recent Manipulations

The extension remembers recently run case, encode/decode, and advanced manipulations. Use **Recent Manipulations** to repeat one of the three newest items immediately, or choose **Browse Recent Manipulations...** to select an older item. The three newest items can also be repeated from the keyboard with **Ctrl+Shift+Alt+F1**, **Ctrl+Shift+Alt+F2**, and **Ctrl+Shift+Alt+F3**.

Your last valid dialog choices and recent manipulations are stored locally, so commonly used operations are ready when Visual Studio starts again.

## Requirements

- Visual Studio 2022 version 17.14 or later.

## Installation

1. In Visual Studio, open **Extensions** > **Manage Extensions**.
2. Search for **String Manipulation**.
3. Install the extension and restart Visual Studio when prompted.

## Usage

1. Select text in an editor, or place the caret on the line to manipulate.
2. Right-click and choose **String Manipulation**.
3. Choose a command, configure it if necessary, and select **OK**.

## Feedback

Please [open an issue](https://github.com/Raffinert/StringManipulation.NET/issues) to report a bug or suggest an improvement.

## License

[Apache License 2.0](LICENSE)
