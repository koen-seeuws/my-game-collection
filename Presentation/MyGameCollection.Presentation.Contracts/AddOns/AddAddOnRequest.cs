namespace MyGameCollection.Presentation.Contracts.AddOns;

/// <summary>An add-on to add to a game in the collection or on the wishlist.</summary>
public record AddAddOnRequest
{
    public required Guid GameKey { get; init; }
    public required string Title { get; init; }
    public AddOnType Type { get; init; }
    public GameFormat Format { get; init; }
    public ItemCondition Condition { get; init; }
    public Completeness Completeness { get; init; }
    public CollectionStatus Status { get; init; }
    public ReleaseDateDto? ReleaseDate { get; init; }
    public DateOnly? PurchaseDate { get; init; }
    public decimal? PurchasePrice { get; init; }
    public PurchaseOrigin? PurchaseOrigin { get; init; }
    public string? Notes { get; init; }
    public string? ThumbnailUrl { get; init; }
    public long? CatalogId { get; init; }
}
