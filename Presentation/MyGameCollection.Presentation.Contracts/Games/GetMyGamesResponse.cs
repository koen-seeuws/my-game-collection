namespace MyGameCollection.Presentation.Contracts.Games;

/// <summary>A game in the collection or on the wishlist, with its add-ons.</summary>
public record GetMyGamesResponse
{
    public required Guid Key { get; init; }

    /// <summary>Send it along when changing it, so changes somebody else made in the meantime are not overwritten.</summary>
    public int Version { get; init; }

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

    /// <summary>The owner's own pictures, in the order they were added.</summary>
    public IReadOnlyList<Guid> PictureKeys { get; init; } = [];

    /// <summary>The own picture chosen as thumbnail. Empty when that is <see cref="ThumbnailUrl"/>.</summary>
    public Guid? ThumbnailPictureKey { get; init; }

    public long? CatalogId { get; init; }
    public IReadOnlyList<AddOnResponse> AddOns { get; init; } = [];

    /// <summary>An add-on (DLC, expansion, pack) of the game.</summary>
    public record AddOnResponse
    {
        public required Guid Key { get; init; }

        /// <summary>Send it along when changing it, so changes somebody else made in the meantime are not overwritten.</summary>
        public int Version { get; init; }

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
}
