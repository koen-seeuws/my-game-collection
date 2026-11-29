using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Abstractions.Queries.FindGameByBarcode;

/// <summary>The catalog game printed on the box with the barcode.</summary>
public record FindGameByBarcodeQueryReply
{
    public required GameReply Game { get; init; }

    /// <summary>The platform the barcode is for, in the catalog's naming. Empty when unknown.</summary>
    public string? PlatformName { get; init; }


    /// <summary>The game in the catalog (IGDB).</summary>
    public record GameReply
    {
        public required long Id { get; init; }
        public required string Name { get; init; }

        /// <summary>The first release anywhere. Empty when unknown.</summary>
        public ReleaseDate? ReleaseDate { get; init; }
        public string? CoverUrl { get; init; }
        public string? ThumbnailUrl { get; init; }

        /// <summary>The platforms the game came out on.</summary>
        public IReadOnlyList<PlatformReply> Platforms { get; init; } = [];
        public IReadOnlyList<string> Genres { get; init; } = [];
        public IReadOnlyList<string> Developers { get; init; } = [];
        public IReadOnlyList<string> Publishers { get; init; } = [];
        public string? Series { get; init; }
        public GameType? Type { get; init; }

        /// <summary>The age ratings of all rating boards, e.g. PEGI 7.</summary>
        public IReadOnlyList<AgeRatingReply> AgeRatings { get; init; } = [];

        /// <summary>How the game can be played. Empty when unknown.</summary>
        public PlayerModes? Players { get; init; }
    }

    /// <summary>A platform the game came out on.</summary>
    public record PlatformReply
    {
        /// <summary>The platform's id in the catalog. Empty when unknown.</summary>
        public long? Id { get; init; }
        public required string Name { get; init; }
        public string? Abbreviation { get; init; }

        /// <summary>How the game can be played on this platform. Empty when unknown.</summary>
        public PlayerModes? Players { get; init; }

        /// <summary>The player counts in <see cref="Players"/> are the most of any of the game's platforms: worth checking.</summary>
        public bool PlayerCountsFromOtherPlatforms { get; init; }

        /// <summary>When the game came out on this platform, per region.</summary>
        public IReadOnlyList<ReleaseReply> Releases { get; init; } = [];
    }

    /// <summary>When the game came out on a platform in a region.</summary>
    public record ReleaseReply
    {
        /// <summary>Empty for a worldwide release.</summary>
        public Region? Region { get; init; }
        public required ReleaseDate ReleaseDate { get; init; }
    }

    /// <summary>An age rating, e.g. PEGI 7.</summary>
    public record AgeRatingReply
    {
        public required string Organization { get; init; }
        public required string Rating { get; init; }
    }
}
