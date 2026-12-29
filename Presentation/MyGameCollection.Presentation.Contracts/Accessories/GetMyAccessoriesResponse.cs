namespace MyGameCollection.Presentation.Contracts.Accessories;

/// <summary>An accessory (controller, memory card, figure...) in the collection or on the wishlist.</summary>
public record GetMyAccessoriesResponse
{
    public required Guid Key { get; init; }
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

    /// <summary>When it was added, in UTC. Empty when that is not known.</summary>
    public DateTime? AddedAt { get; init; }

    public string? Notes { get; init; }
    public string? ThumbnailUrl { get; init; }

    /// <summary>The owner's own pictures, in the order they were added.</summary>
    public IReadOnlyList<Guid> PictureKeys { get; init; } = [];

    /// <summary>The own picture chosen as thumbnail. Empty when that is <see cref="ThumbnailUrl"/>.</summary>
    public Guid? ThumbnailPictureKey { get; init; }
}
