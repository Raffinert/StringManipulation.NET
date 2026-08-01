namespace StringManipulation.Core;

public static class EncodeDecodeTransform
{
    public static string Transform(string action, string mode, string input) => action switch
    {
        "encode" => mode switch
        {
            "md5" => EncodingUtils.ToMd5Hex(input),
            "sha1" => EncodingUtils.ToSha1Hex(input),
            "sha256" => EncodingUtils.ToSha256Hex(input),
            "sha512" => EncodingUtils.ToSha512Hex(input),
            "base64" => EncodingUtils.Base64Encode(input),
            "hex" => EncodingUtils.HexEncode(input),
            "url" => EncodingUtils.UrlEncode(input),
            "unicode" => StringUtil.NonAsciiToUnicode(input),
            _ => input
        },
        "decode" => mode switch
        {
            "base64" => EncodingUtils.Base64Decode(input),
            "hex" => EncodingUtils.HexDecode(input),
            "url" => EncodingUtils.UrlDecode(input),
            "unicode" => StringUtil.EscapedUnicodeToString(input),
            _ => input
        },
        "timestamp" => mode switch
        {
            "iso-to-epoch" => EncodingUtils.IsoToEpochMilliseconds(input.Trim()).ToString(),
            "epoch-to-iso" => long.TryParse(input.Trim(), out var millis)
                ? EncodingUtils.EpochMillisecondsToIso(millis)
                : input,
            _ => input
        },
        _ => input
    };
}
