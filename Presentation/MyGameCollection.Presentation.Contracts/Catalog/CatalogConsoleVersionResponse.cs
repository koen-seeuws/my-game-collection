namespace MyGameCollection.Presentation.Contracts.Catalog;

/// <summary>A model or revision of a catalog console.</summary>
public record CatalogConsoleVersionResponse
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public ReleaseDateDto? ReleaseDate { get; init; }
    public string? LogoUrl { get; init; }
    public string? ThumbnailUrl { get; init; }
}
