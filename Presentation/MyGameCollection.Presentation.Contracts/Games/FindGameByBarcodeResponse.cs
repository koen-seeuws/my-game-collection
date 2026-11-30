namespace MyGameCollection.Presentation.Contracts.Games;

/// <summary>The catalog game printed on the box with a barcode.</summary>
public record FindGameByBarcodeResponse
{
    public required GameResponse Game { get; init; }

    /// <summary>The platform the barcode is for, in the catalog's naming.</summary>
    public string? PlatformName { get; init; }

    /// <summary>The game in the catalog (IGDB).</summary>
    public record GameResponse
    {
        public required long Id { get; init; }
        public required string Name { get; init; }
        public ReleaseDateDto? ReleaseDate { get; init; }
        public string? CoverUrl { get; init; }
        public string? ThumbnailUrl { get; init; }
        public IReadOnlyList<PlatformResponse> Platforms { get; init; } = [];
        public IReadOnlyList<string> Genres { get; init; } = [];
        public IReadOnlyList<string> Developers { get; init; } = [];
        public IReadOnlyList<string> Publishers { get; init; } = [];
        public string? Series { get; init; }
        public GameType? Type { get; init; }
        public IReadOnlyList<AgeRatingResponse> AgeRatings { get; init; } = [];
        public PlayerModesDto? Players { get; init; }
    }

    /// <summary>A platform the game came out on.</summary>
    public record PlatformResponse
    {
        /// <summary>The platform's id in the catalog. Empty when unknown.</summary>
        public long? Id { get; init; }
        public required string Name { get; init; }
        public string? Abbreviation { get; init; }

        /// <summary>How the game can be played on this platform. Empty when unknown.</summary>
        public PlayerModesDto? Players { get; init; }

        /// <summary>The player counts in <see cref="Players"/> are the most of any of the game's platforms: worth checking.</summary>
        public bool PlayerCountsFromOtherPlatforms { get; init; }

        /// <summary>When the game came out on this platform, per region.</summary>
        public IReadOnlyList<ReleaseResponse> Releases { get; init; } = [];
    }

    /// <summary>When the game came out on a platform in a region.</summary>
    public record ReleaseResponse
    {
        /// <summary>Empty for a worldwide release.</summary>
        public Region? Region { get; init; }
        public required ReleaseDateDto ReleaseDate { get; init; }
    }

    /// <summary>An age rating of the game, e.g. PEGI 7.</summary>
    public record AgeRatingResponse
    {
        public required string Organization { get; init; }
        public required string Rating { get; init; }
    }
}
