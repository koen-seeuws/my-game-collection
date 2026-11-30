using System.Diagnostics.CodeAnalysis;

namespace MyGameCollection.Presentation.BlazorWasm.Models;

/// <summary>Checks a typed or scanned barcode before asking the server about it (which checks it again).</summary>
public static class BarcodeInput
{
    /// <summary>The digits of an EAN or UPC barcode (8 to 14 digits; spaces and dashes are left out).</summary>
    public static bool TryNormalize(string? text, [NotNullWhen(true)] out string? digits)
    {
        var candidate = new string((text ?? string.Empty).Where(c => !char.IsWhiteSpace(c) && c != '-').ToArray());
        digits = candidate.Length is >= 8 and <= 14 && candidate.All(char.IsAsciiDigit) ? candidate : null;
        return digits is not null;
    }
}
