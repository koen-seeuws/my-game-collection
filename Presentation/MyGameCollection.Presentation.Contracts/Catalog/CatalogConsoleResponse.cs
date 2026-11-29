namespace MyGameCollection.Presentation.Contracts.Catalog;

/// <summary>A console (platform) in the catalog.</summary>
public record CatalogConsoleResponse
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public string? Abbreviation { get; init; }
    public string? AlternativeName { get; init; }
    public string? Manufacturer { get; init; }
    public ReleaseDateDto? ReleaseDate { get; init; }
    public string? LogoUrl { get; init; }
    public string? ThumbnailUrl { get; init; }
    public IReadOnlyList<CatalogConsoleVersionResponse> Versions { get; init; } = [];
}
