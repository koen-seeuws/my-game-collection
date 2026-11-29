namespace MyGameCollection.Presentation.Contracts.Catalog;

/// <summary>An add-on (DLC, expansion, pack) in the catalog.</summary>
public record CatalogAddOnResponse
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public required AddOnType Type { get; init; }
    public string? GameName { get; init; }
    public ReleaseDateDto? ReleaseDate { get; init; }
    public string? CoverUrl { get; init; }
    public string? ThumbnailUrl { get; init; }
}
