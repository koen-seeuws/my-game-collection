namespace MyGameCollection.Application.Abstractions.Commands.SubmitGameBarcode;

/// <summary>
/// Tells the barcode database (ScanDex) which catalog (IGDB) game and platform a barcode belongs to, after a lookup
/// found no match. ScanDex is shared by everyone who uses it, so this is only sent when the user asks for it.
/// </summary>
/// <exception cref="ArgumentException">The barcode is not an EAN or UPC barcode, or the game or platform is missing.</exception>
/// <exception cref="InvalidOperationException">The catalog does not know the game on that platform, or the barcode is already matched.</exception>
/// <exception cref="Services.CatalogUnavailableException">The barcode database or the catalog is not configured, could not be reached or refused it.</exception>
public record SubmitGameBarcodeCommand : ICommand
{
    /// <summary>The EAN or UPC barcode, as typed or scanned.</summary>
    public required string Barcode { get; init; }

    /// <summary>The game's id in the catalog.</summary>
    public required long CatalogGameId { get; init; }

    /// <summary>The id in the catalog of the platform the copy with this barcode is for.</summary>
    public required long CatalogPlatformId { get; init; }
}
