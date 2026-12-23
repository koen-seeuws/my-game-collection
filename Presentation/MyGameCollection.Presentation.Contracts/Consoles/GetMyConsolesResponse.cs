namespace MyGameCollection.Presentation.Contracts.Consoles;

/// <summary>A console in the collection or on the wishlist.</summary>
public record GetMyConsolesResponse
{
    public required Guid Key { get; init; }

    /// <summary>Send it along when changing it, so changes somebody else made in the meantime are not overwritten.</summary>
    public int Version { get; init; }

    public required string Name { get; init; }
    public required string Manufacturer { get; init; }
    public string? Model { get; init; }
    public string? Colour { get; init; }
    public Region Region { get; init; }
    public ItemCondition Condition { get; init; }
    public Completeness Completeness { get; init; }
    public CollectionStatus Status { get; init; }
    public ReleaseDateDto? ReleaseDate { get; init; }
    public DateOnly? PurchaseDate { get; init; }
    public decimal? PurchasePrice { get; init; }
    public PurchaseOrigin? PurchaseOrigin { get; init; }
    public string? Notes { get; init; }
    public string? ThumbnailUrl { get; init; }

    /// <summary>The owner's own pictures, in the order they were added.</summary>
    public IReadOnlyList<Guid> PictureKeys { get; init; } = [];

    /// <summary>The own picture chosen as thumbnail. Empty when that is <see cref="ThumbnailUrl"/>.</summary>
    public Guid? ThumbnailPictureKey { get; init; }

    public long? CatalogId { get; init; }
}
