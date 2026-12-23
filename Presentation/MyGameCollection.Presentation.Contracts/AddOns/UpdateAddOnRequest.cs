namespace MyGameCollection.Presentation.Contracts.AddOns;

/// <summary>The new details of an add-on.</summary>
public record UpdateAddOnRequest
{
    /// <summary>The version that was changed. When it has another one by now, nothing is saved (409 Conflict).</summary>
    public required int Version { get; init; }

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
