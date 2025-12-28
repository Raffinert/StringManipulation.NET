using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Editor;
using Microsoft.VisualStudio.Extensibility.Shell;
using Microsoft.VisualStudio.RpcContracts.Notifications;
using StringManipulation.Core;
using StringManipulation.VisualStudio.UI;

namespace StringManipulation.VisualStudio;

[VisualStudioContribution]
internal class EncodeDecodeCommand(VisualStudioExtensibility extensibility) : Command
{
    private readonly EditorExtensibility _editor = extensibility.Editor();
    private readonly ShellExtensibility _shell = extensibility.Shell();

    public override CommandConfiguration CommandConfiguration => new("%StringManipulation.EncodeDecode.DisplayName%");

    public override async Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken)
    {
        #pragma warning disable CA2000 // VS host owns the remote control lifecycle
        var dialog = new EncodeDecodeDialog();
        #pragma warning restore CA2000

        var result = await _shell.ShowDialogAsync(
            dialog,
            "Encode / Decode / Timestamp",
            DialogOption.OKCancel,
            cancellationToken);

        if (result != DialogResult.OK)
        {
            return;
        }

        var action = dialog.SelectedAction;
        var mode = dialog.SelectedMode;

        await EditorUtilities.ApplyToSelectionsAsync(_editor, context, cancellationToken, (_, text) =>
        {
            return action switch
            {
                "encode" => mode switch
                {
                    "md5" => EncodingUtils.ToMd5Hex(text),
                    "sha1" => EncodingUtils.ToSha1Hex(text),
                    "sha256" => EncodingUtils.ToSha256Hex(text),
                    "sha512" => EncodingUtils.ToSha512Hex(text),
                    "base64" => EncodingUtils.Base64Encode(text),
                    "hex" => EncodingUtils.HexEncode(text),
                    "url" => EncodingUtils.UrlEncode(text),
                    "unicode" => StringUtil.NonAsciiToUnicode(text),
                    _ => text
                },
                "decode" => mode switch
                {
                    "base64" => EncodingUtils.Base64Decode(text),
                    "hex" => EncodingUtils.HexDecode(text),
                    "url" => EncodingUtils.UrlDecode(text),
                    "unicode" => StringUtil.EscapedUnicodeToString(text),
                    _ => text
                },
                "timestamp" => mode switch
                {
                    "iso-to-epoch" => EncodingUtils.IsoToEpochMilliseconds(text.Trim()).ToString(),
                    "epoch-to-iso" => long.TryParse(text.Trim(), out var millis)
                        ? EncodingUtils.EpochMillisecondsToIso(millis)
                        : text,
                    _ => text
                },
                _ => text
            };
        });
    }
}
