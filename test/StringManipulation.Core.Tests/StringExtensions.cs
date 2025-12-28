#nullable enable
using System;

namespace StringManipulation.Core.Tests;

internal static class StringExtensions
{
    // Polyfill for older target frameworks used by tests.
    public static string ReplaceLineEndings(this string value, string? newLine = null)
    {
        var replacement = newLine ?? Environment.NewLine;
        if (string.IsNullOrEmpty(value))
        {
            return value ?? string.Empty;
        }

        // Normalize to '\n' first, then replace with the desired newline.
        var normalized = value.Replace("\r\n", "\n").Replace("\r", "\n");
        return normalized.Replace("\n", replacement);
    }
}
