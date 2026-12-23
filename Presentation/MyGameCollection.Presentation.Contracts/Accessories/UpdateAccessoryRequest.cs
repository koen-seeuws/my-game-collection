using MyGameCollection.Presentation.Contracts.Pictures;

namespace MyGameCollection.Presentation.Contracts.Accessories;

/// <summary>The new details of an accessory.</summary>
public record UpdateAccessoryRequest
{
    /// <summary>The version that was changed. When it has another one by now, nothing is saved (409 Conflict).</summary>
    public required int Version { get; init; }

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

    /// <summary>What changes about the owner's own pictures of the item. Empty when nothing does.</summary>
    public PictureChangesRequest? Pictures { get; init; }
}
