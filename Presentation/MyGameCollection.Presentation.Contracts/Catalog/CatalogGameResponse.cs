namespace MyGameCollection.Presentation.Contracts.Catalog;

/// <summary>A game in the catalog (IGDB), to prefill the game form.</summary>
public record CatalogGameResponse
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public ReleaseDateDto? ReleaseDate { get; init; }
    public string? CoverUrl { get; init; }
    public string? ThumbnailUrl { get; init; }
    public IReadOnlyList<CatalogPlatformResponse> Platforms { get; init; } = [];
    public IReadOnlyList<string> Genres { get; init; } = [];
    public IReadOnlyList<string> Developers { get; init; } = [];
    public IReadOnlyList<string> Publishers { get; init; } = [];
    public string? Series { get; init; }
    public GameType? Type { get; init; }
    public IReadOnlyList<CatalogAgeRatingResponse> AgeRatings { get; init; } = [];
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
