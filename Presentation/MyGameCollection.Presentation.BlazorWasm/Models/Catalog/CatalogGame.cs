namespace MyGameCollection.Presentation.BlazorWasm.Models.Catalog;

/// <summary>
/// A game in the catalog (IGDB), as the game form uses it, whether it was found by searching, by its id or by a barcode.
/// </summary>
public sealed record CatalogGame
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public ReleaseDateDto? ReleaseDate { get; init; }
    public string? CoverUrl { get; init; }
    public string? ThumbnailUrl { get; init; }
    public IReadOnlyList<CatalogPlatform> Platforms { get; init; } = [];
    public IReadOnlyList<string> Genres { get; init; } = [];
    public IReadOnlyList<string> Developers { get; init; } = [];
    public IReadOnlyList<string> Publishers { get; init; } = [];
    public string? Series { get; init; }
    public GameType? Type { get; init; }
    public IReadOnlyList<CatalogAgeRating> AgeRatings { get; init; } = [];
    public PlayerModesDto? Players { get; init; }

    /// <summary>The age rating on a box for <paramref name="region"/>, e.g. "PEGI 7"; empty when the catalog has none.</summary>
    public string? AgeRatingFor(Region region)
    {
        string[] boards = region switch
        {
            Region.Pal => ["PEGI", "USK", "ACB"],
            Region.NtscU => ["ESRB", "ClassInd"],
            Region.NtscJ => ["CERO"],
            _ => ["PEGI", "ESRB", "CERO"]
        };

        return boards
            .Select(board => AgeRatings.FirstOrDefault(r => r.Organization.Equals(board, StringComparison.OrdinalIgnoreCase)))
            .FirstOrDefault(rating => rating is not null)
            ?.ToString();
    }
}

/// <summary>A platform a catalog game came out on.</summary>
public sealed record CatalogPlatform
{
    /// <summary>The platform's id in the catalog. Empty when unknown.</summary>
    public long? Id { get; init; }

    public required string Name { get; init; }
    public string? Abbreviation { get; init; }

    /// <summary>How the game can be played on this platform. Empty when unknown.</summary>
    public PlayerModesDto? Players { get; init; }

    /// <summary>The player counts in <see cref="Players"/> are the most of any of the game's platforms: worth checking.</summary>
    public bool PlayerCountsFromOtherPlatforms { get; init; }

    public IReadOnlyList<CatalogRelease> Releases { get; init; } = [];

    /// <summary>
    /// The first release on this platform in <paramref name="region"/> (or worldwide). For region-free and other
    /// copies, the first release anywhere. Empty when it did not come out there, as far as the catalog knows.
    /// </summary>
    public ReleaseDateDto? ReleaseDateFor(Region region)
    {
        var inRegion = First(Releases.Where(r => r.Region is null || r.Region == region));
        return inRegion ?? (region is Region.RegionFree or Region.Other ? First(Releases) : null);

        static ReleaseDateDto? First(IEnumerable<CatalogRelease> releases) =>
            releases.Select(r => (ReleaseDateDto?)r.ReleaseDate).Min();
    }
}

/// <summary>When a game came out on a platform; <see cref="Region"/> is empty for a worldwide release.</summary>
public sealed record CatalogRelease(Region? Region, ReleaseDateDto ReleaseDate);

/// <summary>An age rating of a catalog game, e.g. PEGI 7.</summary>
public sealed record CatalogAgeRating(string Organization, string Rating)
{
    public override string ToString() => $"{Organization} {Rating}";
}
