namespace MyGameCollection.Presentation.Contracts.Accessories;

/// <summary>An accessory to add to the collection or the wishlist.</summary>
public record AddAccessoryRequest
{
    public required string Name { get; init; }
    public AccessoryType Type { get; init; }
    public string? Platform { get; init; }
    public string? Manufacturer { get; init; }
    public string? Model { get; init; }
    public string? Colour { get; init; }
    public int Quantity { get; init; } = 1;
    public Region Region { get; init; }
    public ItemCondition Condition { get; init; }
    public Completeness Completeness { get; init; }
    public CollectionStatus Status { get; init; }
    public DateOnly? PurchaseDate { get; init; }
    public decimal? PurchasePrice { get; init; }
    public PurchaseOrigin? PurchaseOrigin { get; init; }
    public string? Notes { get; init; }
    public string? ThumbnailUrl { get; init; }

    /// <summary>
    /// Which of the pictures sent along as files represents the item, counted from 0. Empty when that is the one at
    /// <see cref="ThumbnailUrl"/>.
    /// </summary>
    public int? ThumbnailPictureIndex { get; init; }
}
