namespace MyGameCollection.Presentation.Contracts.Catalog;

/// <summary>An edition (GOTY, Deluxe...) of a catalog game.</summary>
public record GetCatalogGameEditionsResponse
{
    public required long Id { get; init; }
    public required string Edition { get; init; }
    public ReleaseDateDto? ReleaseDate { get; init; }
    public string? CoverUrl { get; init; }
    public string? ThumbnailUrl { get; init; }
}
