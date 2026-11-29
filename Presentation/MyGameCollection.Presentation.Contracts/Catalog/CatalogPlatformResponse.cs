namespace MyGameCollection.Presentation.Contracts.Catalog;

/// <summary>A platform a catalog game came out on.</summary>
public record CatalogPlatformResponse
{
    /// <summary>The platform's id in the catalog. Empty when unknown.</summary>
    public long? Id { get; init; }
    public required string Name { get; init; }
    public string? Abbreviation { get; init; }
    /// <summary>How the game can be played on this platform. Empty when unknown.</summary>
    public PlayerModesDto? Players { get; init; }
    /// <summary>The player counts in <see cref="Players"/> are the most of any of the game's platforms: worth checking.</summary>
    public bool PlayerCountsFromOtherPlatforms { get; init; }
    public IReadOnlyList<CatalogReleaseResponse> Releases { get; init; } = [];

    /// <summary>
    /// The first release on this platform in <paramref name="region"/> (or worldwide). For region-free and other
    /// copies, the first release anywhere. Empty when it did not come out there, as far as the catalog knows.
    /// </summary>
    public ReleaseDateDto? ReleaseDateFor(Region region)
    {
        var inRegion = First(Releases.Where(r => r.Region is null || r.Region == region));
        return inRegion ?? (region is Region.RegionFree or Region.Other ? First(Releases) : null);

        static ReleaseDateDto? First(IEnumerable<CatalogReleaseResponse> releases) =>
            releases.Select(r => (ReleaseDateDto?)r.ReleaseDate).Min();
    }
}
