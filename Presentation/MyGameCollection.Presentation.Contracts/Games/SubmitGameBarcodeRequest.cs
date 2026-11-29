namespace MyGameCollection.Presentation.Contracts.Games;

/// <summary>Tells the barcode database which catalog game and platform a barcode it does not know yet belongs to.</summary>
public record SubmitGameBarcodeRequest
{
    public required string Barcode { get; init; }
    public required long CatalogGameId { get; init; }
    public required long CatalogPlatformId { get; init; }
}
