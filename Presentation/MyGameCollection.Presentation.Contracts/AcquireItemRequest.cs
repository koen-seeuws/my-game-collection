namespace MyGameCollection.Presentation.Contracts;

/// <summary>A game, add-on, console or accessory on the wishlist was bought: it moves into the collection.</summary>
public record AcquireItemRequest
{
    public required DateOnly PurchaseDate { get; init; }
    public decimal? PurchasePrice { get; init; }
    public PurchaseOrigin? PurchaseOrigin { get; init; }
}
