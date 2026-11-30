namespace MyGameCollection.Presentation.Contracts.Catalog;

/// <summary>An add-on (DLC, expansion, pack) in the catalog (IGDB) of a game whose title matches the search.</summary>
public record SearchCatalogAddOnsResponse
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public required AddOnType Type { get; init; }

    /// <summary>The game the add-on is for.</summary>
    public string? GameName { get; init; }
    public ReleaseDateDto? ReleaseDate { get; init; }
    public string? CoverUrl { get; init; }
    public string? ThumbnailUrl { get; init; }
}
