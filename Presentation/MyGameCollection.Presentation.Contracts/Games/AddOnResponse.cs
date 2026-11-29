namespace MyGameCollection.Presentation.Contracts.Games;

/// <summary>An add-on (DLC, expansion, pack) of a game.</summary>
public record AddOnResponse
{
    public required Guid Key { get; init; }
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
