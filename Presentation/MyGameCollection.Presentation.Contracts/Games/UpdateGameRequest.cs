using MyGameCollection.Presentation.Contracts.Pictures;

namespace MyGameCollection.Presentation.Contracts.Games;

/// <summary>The new details of a game in the collection or on the wishlist.</summary>
public record UpdateGameRequest
{
    /// <summary>The version that was changed. When it has another one by now, nothing is saved (409 Conflict).</summary>
    public required int Version { get; init; }

    public required string Title { get; init; }
    public required string Platform { get; init; }
    public string? Edition { get; init; }
    public IReadOnlyList<string> Genres { get; init; } = [];
    public IReadOnlyList<string> Developers { get; init; } = [];
    public IReadOnlyList<string> Publishers { get; init; } = [];
    public string? Series { get; init; }
    public GameType? Type { get; init; }
    public string? AgeRating { get; init; }
    public GameFormat Format { get; init; }
    public PlayerModesDto? Players { get; init; }
    public Region Region { get; init; }
    public ItemCondition Condition { get; init; }
    public Completeness Completeness { get; init; }
    public CollectionStatus Status { get; init; }
    public ReleaseDateDto? ReleaseDate { get; init; }
    public DateOnly? PurchaseDate { get; init; }
    public decimal? PurchasePrice { get; init; }
    public PurchaseOrigin? PurchaseOrigin { get; init; }
    public PlayStatus? PlayStatus { get; init; }
    public DateOnly? CompletedOn { get; init; }
    public string? Notes { get; init; }
    public string? ThumbnailUrl { get; init; }
    public long? CatalogId { get; init; }

    /// <summary>What changes about the owner's own pictures of the item. Empty when nothing does.</summary>
    public PictureChangesRequest? Pictures { get; init; }
}
