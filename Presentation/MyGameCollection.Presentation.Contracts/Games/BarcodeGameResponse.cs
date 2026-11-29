using MyGameCollection.Presentation.Contracts.Catalog;

namespace MyGameCollection.Presentation.Contracts.Games;

/// <summary>The catalog game printed on the box with a barcode.</summary>
public record BarcodeGameResponse
{
    public required CatalogGameResponse Game { get; init; }
    /// <summary>The platform the barcode is for, in the catalog's naming.</summary>
    public string? PlatformName { get; init; }
}
